# SysBot.Base 文档中心

欢迎使用 SysBot.Base 文档！本文档集提供了全面的技术资料，帮助你快速上手并深入使用 SysBot.Base 框架。

## 📚 文档导航

### 核心文档

| 文档 | 描述 | 适合人群 |
|------|------|----------|
| **[项目结构与功能文档](./项目结构与功能文档.md)** | 项目整体概览、架构设计、模块说明 | 所有用户 |
| **[API 参考手册](./API参考手册.md)** | 完整的 API 接口、方法说明、代码示例 | 开发者 |
| **[开发指南](./开发指南.md)** | 环境搭建、Bot 开发、性能优化、调试技巧 | 开发者 |
| **[常见问题 FAQ](./常见问题FAQ.md)** | 疑难解答、故障排查、最佳实践 | 所有用户 |

---

## 🚀 快速开始

### 新手入门（5 分钟上手）

1. **了解项目**
   - 阅读 [项目结构与功能文档](./项目结构与功能文档.md#项目概述)
   - 了解 SysBot.Base 的核心特性和应用场景

2. **环境准备**
   - 安装 .NET 9.0 SDK
   - 准备 Switch 主机（运行 sys-botbase 或 usb-botbase）
   - 参考 [开发指南 - 环境搭建](./开发指南.md#环境搭建)

3. **创建第一个 Bot**
   - 跟随 [API 参考手册 - 快速开始](./API参考手册.md#快速开始)
   - 运行示例代码，验证连接

4. **遇到问题？**
   - 查看 [常见问题 FAQ](./常见问题FAQ.md#连接问题)

### 进阶开发（深入学习）

1. **理解架构**
   - [项目结构与功能文档 - 核心模块](./项目结构与功能文档.md#核心模块)
   - [开发指南 - 架构设计](./开发指南.md#架构设计)

2. **开发自定义 Bot**
   - [开发指南 - 自定义Bot开发](./开发指南.md#自定义bot开发)
   - [API 参考手册 - 实用示例](./API参考手册.md#实用示例)

3. **性能优化**
   - [开发指南 - 性能优化](./开发指南.md#性能优化)
   - [常见问题 FAQ - 性能问题](./常见问题FAQ.md#性能问题)

4. **调试技巧**
   - [开发指南 - 调试技巧](./开发指南.md#调试技巧)
   - [常见问题 FAQ - 开发问题](./常见问题FAQ.md#开发问题)

---

## 📖 按主题浏览

### 连接管理

- **WiFi 连接**
  - [API 参考 - 创建 WiFi 连接](./API参考手册.md#创建-wifi-连接)
  - [FAQ - WiFi 连接失败](./常见问题FAQ.md#q1-wifi-连接失败提示无法连接到远程主机)
  
- **USB 连接**
  - [API 参考 - 创建 USB 连接](./API参考手册.md#创建-usb-连接)
  - [FAQ - USB 连接失败](./常见问题FAQ.md#q2-usb-连接失败提示设备未找到)

- **连接稳定性**
  - [FAQ - 连接时断时续](./常见问题FAQ.md#q3-连接时断时续经常掉线)
  - [开发指南 - 错误处理](./开发指南.md#1-错误处理)

### 内存操作

- **基础读写**
  - [API 参考 - 内存操作](./API参考手册.md#内存操作)
  - [项目文档 - 内存操作支持](./项目结构与功能文档.md#13-内存操作支持)

- **指针操作**
  - [API 参考 - 指针操作](./API参考手册.md#指针操作)
  - [FAQ - 内存读写问题](./常见问题FAQ.md#内存读写问题)

- **批量操作**
  - [API 参考 - 批量读写操作](./API参考手册.md#批量读写操作)
  - [开发指南 - 批量操作优化](./开发指南.md#1-批量操作优化)

### 控制器命令

- **按钮操作**
  - [API 参考 - 按钮命令](./API参考手册.md#按钮命令)
  - [项目文档 - 控制器命令](./项目结构与功能文档.md#3-命令模块)

- **摇杆控制**
  - [API 参考 - 摇杆命令](./API参考手册.md#摇杆命令)
  - [API 参考 - 摇杆操作示例](./API参考手册.md#摇杆操作)

- **键盘输入**
  - [API 参考 - 键盘命令](./API参考手册.md#键盘命令)

### Bot 开发

- **基础结构**
  - [开发指南 - 基础 Bot 结构](./开发指南.md#基础-bot-结构)
  - [API 参考 - 创建自定义 Bot](./API参考手册.md#创建自定义-bot)

- **状态管理**
  - [开发指南 - 状态机 Bot](./开发指南.md#状态机-bot-示例)
  - [项目文档 - Bot 状态管理](./项目结构与功能文档.md#23-状态机制)

- **多 Bot 管理**
  - [API 参考 - Bot 管理](./API参考手册.md#bot-管理)
  - [项目文档 - Bot 运行器](./项目结构与功能文档.md#botrunner)

### 同步机制

- **Bot 同步**
  - [API 参考 - 同步机制](./API参考手册.md#同步机制)
  - [项目文档 - 同步模块](./项目结构与功能文档.md#4-同步模块)

- **协作示例**
  - [API 参考 - 多Bot协作战斗](./API参考手册.md#示例-3-多bot-协作战斗)

### 日志系统

- **基础日志**
  - [API 参考 - 日志系统](./API参考手册.md#日志系统)
  - [项目文档 - 日志模块](./项目结构与功能文档.md#5-日志模块)

- **日志转发**
  - [API 参考 - 日志转发器](./API参考手册.md#日志转发器)
  - [FAQ - Discord 日志转发](./常见问题FAQ.md#q14-需要将日志发送到-discordtelegram)

- **日志管理**
  - [FAQ - 日志文件太大](./常见问题FAQ.md#q13-日志文件太大占用过多磁盘空间)

### 性能优化

- **内存优化**
  - [开发指南 - 内存池使用](./开发指南.md#4-内存池使用)
  - [开发指南 - 缓存机制](./开发指南.md#2-缓存机制)

- **并发控制**
  - [开发指南 - 并行处理](./开发指南.md#3-并行处理)
  - [FAQ - 多个Bot性能下降](./常见问题FAQ.md#q12-多个-bot-同时运行时性能下降)

- **批量操作**
  - [开发指南 - 批量操作优化](./开发指南.md#1-批量操作优化)

### 调试测试

- **调试技巧**
  - [开发指南 - 调试技巧](./开发指南.md#调试技巧)
  - [FAQ - 调试内存读取](./常见问题FAQ.md#q15-如何调试-bot-的内存读取问题)

- **测试策略**
  - [开发指南 - 测试策略](./开发指南.md#测试策略)

---

## 🔍 功能索引

### 连接接口

| 功能 | 文档位置 |
|------|----------|
| 创建 WiFi 连接 | [API 参考 - 快速开始](./API参考手册.md#创建-wifi-连接) |
| 创建 USB 连接 | [API 参考 - 快速开始](./API参考手册.md#创建-usb-连接) |
| 连接测试 | [FAQ - 连接验证](./常见问题FAQ.md#q4-如何验证连接是否正常工作) |
| IConsoleConnectionAsync | [API 参考 - IConsoleConnectionAsync](./API参考手册.md#iconsoleconnectionasync) |
| ISwitchConnectionAsync | [API 参考 - ISwitchConnectionAsync](./API参考手册.md#iswitchconnectionasync) |

### 命令操作

| 功能 | 文档位置 |
|------|----------|
| 点击按钮 | [API 参考 - Click](./API参考手册.md#clickswitchbutton-button-bool-crlf--true) |
| 按住/释放按钮 | [API 参考 - Hold/Release](./API参考手册.md#holdswitchbutton-button-bool-crlf--true) |
| 设置摇杆 | [API 参考 - SetStick](./API参考手册.md#setstickswitchstick-stick-short-x-short-y-bool-crlf--true) |
| 键盘输入 | [API 参考 - TypeKey](./API参考手册.md#typekeyhidkeyboardkey-key-bool-crlf--true) |

### 内存操作

| 功能 | 文档位置 |
|------|----------|
| 读取堆内存 | [API 参考 - ReadBytesAsync](./API参考手册.md#taskbyte-readbytesasyncuint-offset-int-length-cancellationtoken-token) |
| 读取主 NSO | [API 参考 - ReadBytesMainAsync](./API参考手册.md#taskbyte-readbytesmainasync) |
| 读取绝对地址 | [API 参考 - ReadBytesAbsoluteAsync](./API参考手册.md#taskbyte-readbytesabsoluteasync) |
| 批量读取 | [API 参考 - 批量读写](./API参考手册.md#批量读写操作) |
| 指针读取 | [API 参考 - PointerPeek](./API参考手册.md#pointerpeekint-size-ienumerablelong-jumps) |

### Bot 管理

| 功能 | 文档位置 |
|------|----------|
| 自定义 Bot | [开发指南 - 基础结构](./开发指南.md#基础-bot-结构) |
| 状态机 Bot | [开发指南 - 状态机](./开发指南.md#状态机-bot-示例) |
| BotRunner | [API 参考 - BotRunner](./API参考手册.md#botrunner) |
| Bot 同步 | [API 参考 - BotSynchronizer](./API参考手册.md#botsynchronizer) |

---

## 💡 实用示例

### 完整 Bot 示例

- [自动钓鱼 Bot](./API参考手册.md#示例-1-自动钓鱼-bot)
- [物品收集 Bot](./API参考手册.md#示例-2-物品收集-bot)
- [多Bot 协作战斗](./API参考手册.md#示例-3-多bot-协作战斗)
- [指针追踪器](./API参考手册.md#示例-4-指针追踪器)
- [批量内存修改](./API参考手册.md#示例-5-批量内存修改)

### 设计模式示例

- [工厂模式](./开发指南.md#1-工厂模式-factory-pattern)
- [模板方法模式](./开发指南.md#2-模板方法模式-template-method-pattern)
- [策略模式](./开发指南.md#3-策略模式-strategy-pattern)
- [观察者模式](./开发指南.md#4-观察者模式-observer-pattern)

---

## 🛠️ 故障排查

### 常见问题快速链接

| 问题类型 | 文档位置 |
|---------|----------|
| WiFi 连接失败 | [FAQ - Q1](./常见问题FAQ.md#q1-wifi-连接失败提示无法连接到远程主机) |
| USB 连接失败 | [FAQ - Q2](./常见问题FAQ.md#q2-usb-连接失败提示设备未找到) |
| 内存读取全零 | [FAQ - Q5](./常见问题FAQ.md#q5-读取的内存数据总是全零或错误) |
| 写入无效果 | [FAQ - Q6](./常见问题FAQ.md#q6-写入内存后没有效果) |
| Bot 执行慢 | [FAQ - Q11](./常见问题FAQ.md#q11-bot-运行缓慢cpu-占用高) |
| Bot 卡住 | [FAQ - Q9](./常见问题FAQ.md#q9-bot-在某个步骤卡住不动) |

---

## 📦 版本信息

- **当前版本**: .NET 9.0
- **语言版本**: C# 14.0 (Latest)
- **主要依赖**:
  - NLog 5.4.0
  - LibUsbDotNet 2.2.29

---

## 🤝 贡献指南

我们欢迎社区贡献！你可以通过以下方式参与：

1. **报告问题**: 在 GitHub Issues 提交 bug 或功能请求
2. **改进文档**: 提交文档更正或补充
3. **贡献代码**: 提交 Pull Request
4. **分享经验**: 在社区分享你的 Bot 和经验

---

## 📞 获取帮助

如果文档没有解答你的问题：

1. 🔍 搜索 [GitHub Issues](https://github.com/Eppin/SysBot.Base/issues)
2. 💬 加入 Discord 社区讨论
3. 📧 联系项目维护者
4. 📖 阅读源代码（最权威的文档！）

---

## 📝 文档更新日志

| 日期 | 版本 | 更新内容 |
|------|------|----------|
| 2024 | 1.0 | 初始版本，包含完整的技术文档 |

---

**祝你使用 SysBot.Base 开发愉快！** 🎮✨
