# Advanced Costume Controller

ACC 扫描 Costumes Root 下的服装、变体与部件，一次生成动画、Avatar 菜单、同步参数、
FX、骨架与图标，完成 VRChat 换装配置。
字段和完整操作见[包内手册](../Assets/UnityBox/AdvancedCostumeController/README.md)。

## 0.6.2 在主面板调整阈值

在「配置 → 优化服装配色」绑定对照记录后，直接输入最少节省量、最大平均 RGB 误差和最大超差像素百分比。按 Enter 或移出输入框会保存到该记录，下面的判定立即更新。重新生成才会改动服装材质。可用 Undo/Redo 撤销或重做；多个分类引用同一记录时共用阈值。

## 0.6.1 配色对照与回退

在服装分类的「优化服装配色」下绑定对照记录。用同平台的作者材质包、优化材质包及同机位 PNG 测量。默认至少节省 1 MiB，每个视角平均 RGB 通道差最多 1/255，任一通道差超过 16/255 的前景像素最多占 0.1%。生成时任何一项未通过都会保留作者材质。现有分类可按需启用。[取样与调节方法](../Assets/UnityBox/AdvancedCostumeController/README.md#按实测外观和包体收益决定是否优化)

## 0.6.0 配色优化与预设

打开 ACC，在「配置」中选择服装根节点。「优化服装配色」在新分类默认开启。生成器检查各选项的材质与动画，兼容的材质共用贴图或颜色属性，不符合条件的选项沿用原切换。关掉开关再生成，即可恢复作者材质。分类根的 `ACCChoiceProfile` 可保存颜色名称、图标和对应的穿搭预设。生成遮罩需要兼容的 lilToon；只改颜色的兼容材质可沿用原 Shader。

需要合并条纹和重复印花时，可另在头像上添加 **ACC Shared Albedo Regions**，指定 Renderer 与槽位。Windows D3D 构建会核对实际压缩块与占用，符合条件且有净节省时才生成图集。安装、支持范围和回退条件见[包内手册](../Assets/UnityBox/AdvancedCostumeController/README.md#从作者材质自动生成换色遮罩)。

## 0.5.3 组件引用与 Inspector

ACC 三种 Runtime 标记的类名、程序集、字段与固定脚本 GUID 保持。0.4.13 旧 ZIP 没有
metadata 形成的随机引用通过本包的
`Tools/UnityBox/Advanced Costume Controller/Upgrade Component References` 手动批量重连。
菜单确认一次后处理整个 Assets，自动识别三种 ACC 标记；未保存编辑和依赖保留。
完整操作与本包备份目录见[组件引用手册](ComponentReferences.md)。

材质变体 Inspector 不在打开时初始化；外部来源选择留在 Editor 临时状态，显式应用、
分析或刷新才提交并记录 Undo。无效材质槽保留存储值，PartGroup Exclude 保留 GroupName。
当前升级与源参数保全结果见[本轮记录](Verification/ComponentReferences/README.md)。

## 工作流

| 入口 | 功能 | 依赖 |
| --- | --- | --- |
| Tools > UnityBox > Advanced Costume Controller > Open | 完整 Avatar 换装生成 | Unity2022.3、SDK Base/Avatars≥3.7.3、MA≥1.18 |
| Tools > UnityBox > Advanced Costume Controller > Upgrade Component References | 一次确认升级整个 Assets 的 ACC 旧引用 | Unity2022.3 |

1. 选择 Costumes Root，设置参数前缀与 `Assets/...` 输出目录，刷新服装预览。
2. 使用 `ACCOutfitMarker` 显式声明服装；配置本体、变体、部件与持久分组。
3. 按需启用 Parts Control、Custom Mixer、独立混搭参数和默认服装/变体。
4. 点击生成，安装 MA 菜单、同步参数和 FX，按选项生成图标并配置服装骨架。

主面板仅提供完整 Avatar 生成；缺少 SDK/MA 时提示安装依赖。普通 Controller 面板和输出
选项已移除，已有输出资产保留。`Scanner`、`OutfitData`、`AnimationBuilder` 等核心算法
独立于 SDK，继续供 Avatar 生成和原生测试使用。批处理可调用
`Generator.Execute(outfits, indexMap, defaultOutfit, false)`。

## Parts 与 Mixer

主选择从0连续编号，Mixer 值紧接最后一个普通服装值。正常选择激活对应服装组，Parts
参数分别控制部件。共享 Mixer 打开基础服装组并复用普通部件参数；独立 Mixer 的每个
槽位用0表示关闭、1..N选择本体或变体候选。切回普通选择会恢复相应服装组及其部件。

临时分组可保存为 `ACCPartGroupMarker`。材质规则由 `ACCVariantMaterialOverride`
提供，全局替换与 Renderer 槽位替换共同参与动画和图标，精准槽位规则优先。

Animator 使用 Float 读取离散选择，Avatar 表达式使用 Bool、Int或压缩位；
Avatar 的离散输入由平台参数服务提供。每个 ACC 实例使用独立前缀。

## 参数压缩与预算

压缩把多值选择编码为同步 Bool 位，Animator 内保留本地选择值。多个选择域共用一个
编码/解码层：本地状态写入本域位，远端状态从同步位恢复本域选择值。三选一占2bit，
七选一占3bit，普通同步 Int 占8bit；二选一直接使用1bit Bool。

窗口预览显示本 ACC 的同步位数和压缩结构。完整安装还通过 NDMF 的公开 ParameterInfo
查询整个 Avatar 的参数成本，包含 Descriptor、其它 MA 控件和本次结果，按256bit预算
检查。超过预算的生成会恢复原菜单及 Controller，并显示实际成本。

## 生成资产和 Undo

每次生成在场景、根身份与前缀命名空间下创建新的 `Build[ n]`，同时包含
Controller、Animations 和本次自动图标。旧 Build 持续保留，因此重新生成后的场景 Undo
可恢复旧 Controller、菜单、参数与图标引用，Redo 再切回新结果。

生成异常时撤回本次场景操作并清理本次 Build；既有输出保留。关闭自动图标时沿用菜单
展示快照中的原图标。更改菜单文字不改变参数，特殊路径字符使用稳定哈希区分身份。

## 图标与材质

图标在自有 Preview Scene 中克隆 Avatar，通过专用 Layer 与正交相机渲染原 Renderer，
输出透明256×256 PNG。服装图标使用共同取景框，部件按自身 Bounds 取景；材质变体逐项
恢复源材质后应用替换，源对象的材质、层与激活状态保持原值。新图标写入当前 Build 的
MenuIcons，历史图标继续支持 Undo。

## 行为测试和性能

真实 Animator 测试按普通选择→切换服装→Mixer→返回普通选择驱动参数，同时检查四个
部件和两个服装组；共享与独立 Mixer 分别运行。压缩测试在真实 Animator 中选择本地
编码、远端解码状态，并核对真实 SDK ParameterDriver 的位和选择值。

安装测试执行重复生成、Undo/Redo和预算超额回滚。图形场景实际渲染红/绿材质变体，
读取PNG验证尺寸、非透明像素与颜色差异。独立 Player 探针构建运行两种 Mixer 和 Parts。

性能场景测量2/8/24套服装及每套两个部件的完整资产生成；另在预热后采集9组、每组
512帧的 Animator.Update。图标场景预热后采集5组双图渲染和资产导入时延。
环境、测量值与命令见[性能记录](Performance.md)，测试执行见[测试指南](Testing.md)。

## 参数冲突与恢复

Avatar 生成同时检查整 Avatar 的参数类型与256bit预算。其它控件已声明同名但不同类型的参数时，生成结果明确列出冲突名称，保留原安装与旧 Build，删除本次未完成的 Build；修改前缀或统一参数类型后再生成。

整 Avatar 冲突检查使用参数提供组件的归属，重映射后的参数名也参与检查。重新生成保留服装根上用户已有的同类型共享声明；旧版迁移只移除实际迁入菜单的声明，已有菜单中的同名项不会导致根上的用户声明被删除。
