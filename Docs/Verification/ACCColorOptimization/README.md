# ACC 0.6.0 配色验证

2026-11-30 在 Windows 11、Unity 2022.3.22f1、D3D11 执行。VPM 包目录的 Git tree 为 `2d96e6257067d578f14477c285992bcd685a5a03`。打包时从 Git 暂存树导出，逐个核对 ZIP 的 184 个文件；隔离工程中用于运行测试的已跟踪文件与发布源一致（归一化文本换行）。本地编辑器已有的五个未跟踪 sidecar 未纳入发布包。XML、Player 报告及 ZIP 的 SHA-256 见[结构化记录](../../VerificationResults.json)。

| 范围 | 实测 |
|---|---|
| 无 VRChat 与 lilToon 的 ACC core | 77/77 |
| VRChat SDK 3.10.6、MA 1.19.0、NDMF 1.15.1、lilToon 2.4.1 | 125/125，包含 core |
| 两个区域 Shader 位于源码仓库的 Assets 目录 | 2/2，原生与配色前向通道均在 D3D11 编译 |
| Windows x64 Mono Player | 构建成功，运行 3 个场景、42 帧、61 项输出检查 |

覆盖默认开启、关闭并重新生成、切换根节点、恢复作者材质和再次开启；另验证作者动画优先、裁切 alpha、材质状态差异回退、共享图案块与 mip 尾部。功能测试包含图形用例，未跳过任何选中的测试。Player 验证基本动画、ACC 部件与 Mixer；不把该测试记作遮罩 GPU 耗时基准。

## 复跑

用 `scripts/unity/test_project.py prepare --repo . --project <隔离目录> --package AdvancedCostumeController --dependency-cache <缓存>` 准备 core，再为完整工程增加 `--profile vrc --offline --dependency nadena.dev.ndmf --dependency nadena.dev.modular-avatar --dependency jp.lilxyzw.liltoon`。缓存取真实包，UTF 1.1.33、NUnit 1.0.6、Collections 2.1.4。Windows 以 `subst U: <隔离根>` 缩短备份路径。执行以下各范围：

- D3D11 Editor 使用 `-batchmode -projectPath U:/cfinal -runTests -testPlatform EditMode -testCategory !UnityBoxPerformance -assemblyNames UnityBox.AdvancedCostumeController.Core.Tests -testResults U:/core-final.xml`。完整工程改为 `U:/vfinal`，程序集同时包含 Core.Tests 和 Editor.Tests。
- 在另一份完整工程把配色 Shader 目录及其 meta 移到 `Assets/UnityBox/AdvancedCostumeController/PaletteShaders`，执行 `-testFilter RegionShaderResolvesSiblingIncludes`。
- Player 使用仓库 `scripts/unity/verification` 中的运行探针与构建器。隔离副本中将目标选为 StandaloneWindows64、文件名设为 `UnityBoxPlayer.exe`，省去其他插件的专用预算探针。设置 `UNITYBOX_REQUIRED_PLAYER_PROVIDERS=CostumeRuntimeTests` 和输出目录，运行 `-executeMethod UnityBoxPlayerBuilder.Build` 后执行生成的 Player，传入 `-batchmode -nographics -unityboxReport <报告路径>`。
- 本地运行 `py -3.13 -X utf8 -B -m unittest discover -s .github/scripts -p 'test_*.py'`。Windows 为 19/23，四项为现有 CRLF 和 POSIX 执行权限差异。发布流水线会在 Ubuntu 重跑同一套用例。
