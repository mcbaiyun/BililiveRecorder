<div style="text-align:center">
<img width="20%" src=".github/assets/logo.svg">

# mikufans录播姬

[![Build and Test](https://github.com/BililiveRecorder/BililiveRecorder/actions/workflows/build.yml/badge.svg?branch=dev)](https://github.com/BililiveRecorder/BililiveRecorder/actions/workflows/build.yml)
[![Version](https://img.shields.io/github/tag/Bililive/BililiveRecorder.svg?label=Version)](#)
[![License](https://img.shields.io/github/license/Bililive/BililiveRecorder.svg)](#)
[![Crowdin](https://badges.crowdin.net/bililiverecorder/localized.svg)](https://crowdin.com/project/bililiverecorder)

</div>

> **Fork 说明**
>
> 本仓库是 [`BililiveRecorder/BililiveRecorder`](https://github.com/BililiveRecorder/BililiveRecorder) 的一个 fork，由 `mcbaiyun` 出于学习和研究目的维护，与上游项目无官方关联。本分支在保留上游功能的基础上做了少量增补，主要是：当直播间只提供 HLS/fMP4 流时，调用外部 ffmpeg 进行**仅转封装（不重编码）**后继续沿用原本的 FLV 录制管线。
>
> 相关增补的来源是学习和研究过程中的问题排查，不保证与上游后续版本完全兼容，也不代表上游项目的立场。

## 安装

在 [rec.danmuji.org](https://rec.danmuji.org) 提供了有自动更新功能的安装包。

或者也可以在 [releases](https://github.com/BililiveRecorder/BililiveRecorder/releases) 页面下载 “绿色版” 压缩包，没有版本检查和更新功能。你可以 watch 本仓库的新版本发布（点击 “Watch” 、点击 “Custom”、勾选 “Releases”）。

命令行版可执行文件可以在 [releases](https://github.com/BililiveRecorder/BililiveRecorder/releases) 页面下载，支持 Linux、 macOS 和 Windows 系统。

可以在 [Docker Hub `bililive/recorder`](https://hub.docker.com/r/bililive/recorder) 或 [`ghcr.io/bililiverecorder/bililiverecorder`](https://github.com/bililiverecorder/BililiveRecorder/pkgs/container/bililiverecorder) 拉取 Docker 镜像。

安装使用教程在 [rec.danmuji.org/install/versions](https://rec.danmuji.org/install/versions/)。

### HLS/fMP4 流的回退支持（本 fork 增补）

部分直播间可能不再返回可直接录制的 FLV 流，而只提供 HLS/fMP4（`.m3u8`）。此时本分支会调用外部 `ffmpeg` 把流**仅转封装**为 FLV 后交给原本的录制管线，不会重新编码，画质不受影响。

- Windows：把 `ffmpeg.exe` 放在程序目录或当前目录，或加入 `PATH`
- Linux/macOS：安装 `ffmpeg` 并确保 `ffmpeg` 在 `PATH` 中
- 也可以通过环境变量 `BILILIVE_RECORDER_FFMPEG` 显式指定可执行文件完整路径

如果直播间本身提供 FLV 流，则行为与上游一致，不需要 ffmpeg。

## 功能

- 使用简单
- 主播开播后自动开始录制
- 同时录制多个直播间
- 自动修复mikufans直播服务器导致的各种问题
- 工具箱模式，用于修复旧版录播姬或其他软件录的视频文件<sup>1</sup>
- 核心录制逻辑为纯 C# 实现；仅在 HLS/fMP4 回退场景下需要外部 ffmpeg 做仅转封装<sup>2</sup>
- 开源！

<sup>1</sup>：仅限未经处理的直接从直播服务器下载的原始FLV文件。 如果录播是用 FFmpeg 录制的或处理过的就无法修复了，FFmpeg 会进一步损坏有问题的文件。  
<sup>2</sup>：录播姬桌面版内含了一个 mini 版 FFmpeg 用于工具箱内的转封装功能；本 fork 的 HLS/fMP4 回退录制会调用外部 ffmpeg，仅转封装，不重编码。

## 版本号

本项目从 2.0.0 开始使用 Semantic Versioning。

请注意各个项目（比如 `BililiveRecorder.Flv`）的 .NET API 就算是 public 的也属于内部实现，所以不保证任何版本之间源代码接口的兼容性。

## 编译

注意：需要有完整的 git 历史才能生成版本号。

WPF 版：

```powershell
cd BililiveRecorder.WPF
msbuild -t:restore
msbuild
```

命令行版：

```sh
# Build WebUI, optional
git submodule update --init --recursive
./webui/build.sh
# For building on Windows:
# ./webui/build.ps1

dotnet build BililiveRecorder.Cli
```

## 项目结构

Project | Target |
:--- |:--- |
BililiveRecorder.Flv | .NET Standard 2.0 |
BililiveRecorder.Core | .NET Standard 2.0 |
BililiveRecorder.Toolbox | .NET Standard 2.0 |
BililiveRecorder.WPF | .NET Framework 4.7.2 |
BililiveRecorder.Web | .NET 6 |
BililiveRecorder.Cli | .NET 6 |

```mermaid
graph BT
    toolbox(BililiveRecorder.Toolbox) --> flv(BililiveRecorder.Flv)
    core(BililiveRecorder.Core) --> flv
    wpf(BililiveRecorder.WPF) --> core
    wpf --> toolbox
    cli(BililiveRecorder.Cli) --> toolbox
    cli ---> core
    web(BililiveRecorder.Web) --> core
    cli --> web
```

## 参考资料 & 鸣谢

- [Adobe Flash Video File Format Specification 10.1.2.01.pdf](https://www.adobe.com/content/dam/acom/en/devnet/flv/video_file_format_spec_v10_1.pdf)
- [coreyauger/flv-streamer-2-file](https://github.com/coreyauger/flv-streamer-2-file) 曾在本项目开发早期作为参考
- [zyzsdy/biliroku](https://github.com/zyzsdy/biliroku): (大概是)第一个mikufans直播录播工具
