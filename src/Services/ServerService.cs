using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using ParaisoLauncher.Models;

namespace ParaisoLauncher.Services;

/// <summary>
/// Implementation of the SA:MP query protocol
/// (https://sampwiki.blast.hk/wiki/Query_Mechanism).
///
/// A query packet is: "SAMP" + 4 IP bytes + 2 port bytes + 1 opcode byte.
/// Opcode 'i' returns server info (players, max players, hostname, gamemode),
/// opcode 'c' returns the connected player list.
/// </summary>
public sealed class ServerService : IServerService
{
    private const int TimeoutMs = 3000;

    // SA:MP answers strings in the server's local codepage; Latin-1 keeps
    // western characters readable without pulling in codepage tables.
    private static readonly Encoding TextEncoding = Encoding.Latin1;

    public async Task<ServerStatus> QueryAsync(string host, int port, CancellationToken cancellationToken = default)
    {
        try
        {
            var addresses = await Dns.GetHostAddressesAsync(host, cancellationToken).ConfigureAwait(false);
            var ip = addresses.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork)
                     ?? throw new SocketException((int)SocketError.HostNotFound);

            using var udp = new UdpClient();
            udp.Connect(ip, port);

            // Measure ping with the 'i' (info) query round trip.
            var stopwatch = Stopwatch.StartNew();
            var infoResponse = await SendQueryAsync(udp, ip, port, 'i', cancellationToken).ConfigureAwait(false);
            stopwatch.Stop();

            if (infoResponse is null)
                return ServerStatus.Offline;

            var status = ParseInfo(infoResponse, (int)stopwatch.ElapsedMilliseconds);

            // Player list ('c') is only served by SA:MP when few enough players
            // are online; treat a missing answer as "no list available".
            var clientResponse = await SendQueryAsync(udp, ip, port, 'c', cancellationToken).ConfigureAwait(false);
            var players = clientResponse is null
                ? Array.Empty<PlayerInfo>()
                : ParsePlayers(clientResponse);

            return new ServerStatus
            {
                IsOnline = true,
                PlayersOnline = status.Players,
                MaxPlayers = status.MaxPlayers,
                PingMs = status.PingMs,
                HostName = status.HostName,
                GameMode = status.GameMode,
                Language = status.Language,
                Players = players,
            };
        }
        catch
        {
            // Any network failure (timeout, DNS, unreachable) means "offline".
            return ServerStatus.Offline;
        }
    }

    /// <summary>Sends one query packet and awaits the response payload (or null on timeout).</summary>
    private static async Task<byte[]?> SendQueryAsync(UdpClient udp, IPAddress ip, int port, char opcode, CancellationToken cancellationToken)
    {
        var packet = BuildPacket(ip, port, opcode);
        await udp.SendAsync(packet, cancellationToken).ConfigureAwait(false);

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeoutMs);
        try
        {
            var result = await udp.ReceiveAsync(timeout.Token).ConfigureAwait(false);
            // Response echoes the 11-byte header; payload starts at byte 11.
            return result.Buffer.Length > 11 ? result.Buffer[11..] : null;
        }
        catch (OperationCanceledException)
        {
            return null;
        }
    }

    private static byte[] BuildPacket(IPAddress ip, int port, char opcode)
    {
        var packet = new byte[11];
        packet[0] = (byte)'S';
        packet[1] = (byte)'A';
        packet[2] = (byte)'M';
        packet[3] = (byte)'P';
        ip.GetAddressBytes().CopyTo(packet, 4);
        packet[8] = (byte)(port & 0xFF);
        packet[9] = (byte)(port >> 8 & 0xFF);
        packet[10] = (byte)opcode;
        return packet;
    }

    private static (int Players, int MaxPlayers, int PingMs, string HostName, string GameMode, string Language)
        ParseInfo(byte[] payload, int pingMs)
    {
        using var reader = new BinaryReader(new MemoryStream(payload));

        reader.ReadByte();                       // password flag (unused here)
        int players = reader.ReadUInt16();
        int maxPlayers = reader.ReadUInt16();
        var hostName = ReadString(reader, 4);    // strings are length-prefixed (uint32)
        var gameMode = ReadString(reader, 4);
        var language = ReadString(reader, 4);

        return (players, maxPlayers, pingMs, hostName, gameMode, language);
    }

    private static IReadOnlyList<PlayerInfo> ParsePlayers(byte[] payload)
    {
        using var reader = new BinaryReader(new MemoryStream(payload));

        int count = reader.ReadUInt16();
        var players = new List<PlayerInfo>(count);
        for (var i = 0; i < count; i++)
        {
            var name = ReadString(reader, 1);    // player names use a byte length prefix
            var score = reader.ReadInt32();
            players.Add(new PlayerInfo { Name = name, Score = score });
        }
        return players;
    }

    private static string ReadString(BinaryReader reader, int lengthPrefixBytes)
    {
        var length = lengthPrefixBytes == 1 ? reader.ReadByte() : (int)reader.ReadUInt32();
        return TextEncoding.GetString(reader.ReadBytes(length));
    }
}
