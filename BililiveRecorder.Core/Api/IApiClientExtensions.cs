using System;
using System.Linq;
using System.Threading.Tasks;
using Serilog;
using static BililiveRecorder.Core.Api.Model.RoomPlayInfo;

namespace BililiveRecorder.Core.Api
{
    internal static class IApiClientExtensions
    {
        public static async Task<(CodecItem? avc, CodecItem? hevc)> GetCodecItemInStreamUrlAsync(this IApiClient apiClient, int roomid, int qn, ILogger logger)
        {
            var apiResp = await apiClient.GetStreamUrlAsync(roomid: roomid, qn: qn).ConfigureAwait(false);
            var url_data = apiResp?.Data?.PlayurlInfo?.Playurl?.Streams;

            if (url_data is null) throw new Exception("playurl is null");

            var codecDetails = url_data
                .SelectMany(stream => (stream.Formats ?? Array.Empty<FormatItem>())
                    .SelectMany(format => (format.Codecs ?? Array.Empty<CodecItem>())
                        .Select(codec => new
                        {
                            stream.ProtocolName,
                            format.FormatName,
                            codec.CodecName,
                            codec.CurrentQn,
                            AcceptQn = codec.AcceptQn,
                            Host = codec.UrlInfos?.FirstOrDefault()?.Host
                        })))
                .ToArray();
            logger.Debug("直播流编码信息 RoomId {RoomId} Qn {Qn}: {Codecs}", roomid, qn, codecDetails);

            var flvCodecs = url_data.FirstOrDefault(x => x.ProtocolName == "http_stream")
                ?.Formats?.FirstOrDefault(x => x.FormatName == "flv")?.Codecs;
            var hlsCodecs = url_data.FirstOrDefault(x => x.ProtocolName == "http_hls")
                ?.Formats?.FirstOrDefault(x => x.FormatName == "fmp4")?.Codecs;

            var useHls = flvCodecs is null || flvCodecs.Length == 0;
            var codecs = useHls ? hlsCodecs : flvCodecs;
            if (codecs is null || codecs.Length == 0) throw new Exception("no supported stream");

            if (useHls)
                logger.Information("未找到 FLV 流，改用 HLS/fMP4 流并通过 ffmpeg 转封装为 FLV 后录制");

            var avc = codecs.FirstOrDefault(x => x.CodecName == "avc");
            var hevc = codecs.FirstOrDefault(x => x.CodecName == "hevc");

            return (avc, hevc);
        }
    }
}
