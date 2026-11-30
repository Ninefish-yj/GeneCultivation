## 改了什么

<!-- 一句话说清；涉及多个模块时按模块列，不要贴 diff -->

## 为什么

<!-- 旧行为的问题、触发条件、影响范围 -->

## 怎么验证

<!-- 写命令和结果，不要只写"已测试" -->
- [ ] `python tools/check-boundaries.py --strict`
- [ ] `python tools/check-wiki-links.py`
- [ ] `python tools/check-file-size.py`
- [ ] `dotnet test tests/GeneCultivation.Tests.csproj`（__ passed）

## 风险与回滚

<!-- 可能出问题的地方；回滚只需 revert 哪一条提交 -->

- 风险：
- 回滚：

---

<!--
自审：
- diff 里没有调试输出、注释掉的代码、临时文件
- 版本号 / mod.json / README 更新记录已同步
- 新增本地化键在 10 个语言包里都不缺
代理提交：请在提交信息末尾保留 Agent: <name>
-->
