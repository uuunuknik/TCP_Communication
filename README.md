# 🔌 TCP Communication — ACF Station Data Relay

A real-time TCP communication application built with **C# / .NET Framework** that acts as a **middleware relay** on the production line — receiving data from a PLC and barcode reader, then forwarding commands to a robot automatically.

---

## 📋 Overview

This application bridges communication between hardware devices on the factory floor at the **ACF station** in a live production line. Once started, it runs continuously in the background — listening for incoming data and relaying it to the robot instantly without manual intervention.

---

## ⚙️ How It Works

```
PLC + Barcode Reader
        ↓  (sends data via TCP)
TCP Communication App  ← runs as infinite loop, waiting for trigger
        ↓  (relays data via TCP)
      Robot
```

1. **PLC and barcode reader** send data to the TCP app via TCP protocol
2. **TCP app receives** the incoming data and processes it
3. **TCP app forwards** the data/command to the robot automatically
4. App continues waiting for the next trigger — runs until user stops the program

---

## 📋 Features

- 🔄 **Real-time data relay** — instantly bridges PLC/barcode reader to robot
- ♾️ **Continuous listening loop** — runs indefinitely until manually stopped
- ⚡ **Trigger-based automation** — no manual input required during operation
- 🏭 **Production line ready** — deployed and used on live CCET factory floor
- 🔌 **Multi-device communication** — handles PLC, barcode reader, and robot simultaneously

---

## 🛠️ Tech Stack

| Technology | Details |
|---|---|
| Language | C# |
| Framework | .NET Framework |
| UI | Windows Forms (WinForms) |
| Protocol | TCP/IP |
| Devices | PLC, Barcode Reader, Industrial Robot |
| IDE | Visual Studio |

---

## 🚀 Getting Started

### Prerequisites
- Windows OS
- Visual Studio 2019 or later
- .NET Framework 4.x
- Network connection to PLC and robot controller

### Installation
1. Clone the repository
```bash
git clone https://github.com/uuunuknik/TCP_Communication.git
```
2. Open `TCP_Auto_ACF.sln` in Visual Studio
3. Build the solution (`Ctrl + Shift + B`)
4. Run the project (`F5`)

> ⚠️ **Note:** Requires active network connection to PLC and robot on the production line for full functionality.

---

## 📁 Project Structure

```
TCP_Communication/
├── TCP_Auto_ACF/           # Main application
├── Setup_TCP_Auto_ACF/     # Setup/installer project
└── TCP_Auto_ACF.sln
```

---

## 💡 Use Case

Deployed on a live production line at **CCET (Cal Comp Electronics Thailand)** — ACF station. The system eliminates manual data transfer between devices, allowing the PLC and barcode reader to trigger robot actions automatically in real time without operator intervention.

---

## 👨‍💻 Author

**uuunuknik** — [GitHub Profile](https://github.com/uuunuknik)

---

> *Built with C# | Deployed on live industrial production line at CCET*
