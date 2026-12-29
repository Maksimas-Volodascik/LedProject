# WS2811 LED Pixel Controller
 
A C# program that runs light effects on 12 V WS2811 LED strings from a Raspberry Pi 5.
 
## Overview
 
The controller calculates a color for every LED and sends it to the strings over a single data line. It switches between effects automatically and picks a random color palette.
 
## Features
 
### Effects
 
| Effect | What it does |
| --- | --- |
| Blinker | Lights every second LED and moves the colors along twice a second |
| Fader | Fades every second LED in and out |
| LayerBounce | Moves one lit ring up and down the tree |
| Snowfall | Drops white flakes that settle and melt at the bottom |
| Spinner | Rotates the palette colors around the tree |
| Twinkle | Brightens and dims random LEDs |
 
### Color Palettes
 
Currently there are 58 color palettes that are picked at random.
 
## Hardware
 
### Components
 
- Raspberry Pi 5 (2 GB)
- microSD card
- Raspberry Pi power supply
- 7 × 50 WS2811 LED strings, 12 V (350 LEDs)
- LED power adapter, 12 V, 5 A
- DC barrel jack adapter
- Blade fuse and holder 
- 1000 µF capacitor 
- SN74AHCT125N level shifter
- 330 Ω resistor
- 2 push-in connectors
- JST-SM connector
- Breadboard and jumper wires
 
### Wiring
 
> **Disconnect** all power before changing the wiring. Never connect 12 V to the Raspberry Pi or the breadboard.
 
**Raspberry Pi to breadboard**
 
| Pi pin | Function | Breadboard |
| --- | --- | --- |
| 2 | 5 V | 5 V rail |
| 19 | GPIO 10 (SPI MOSI) | b21 |
| 25 | Ground | Ground rail |
 
**Level shifter and data line**
 
The SN74AHCT125N raises the Pi's 3.3 V data signal to 5 V. It sits across the middle gap, from e20 to f26.
 
| Part | Breadboard | Connects to |
| --- | --- | --- |
| Pin 1 (output enable) | row 20, left | Ground rail |
| Pin 2 (input) | row 21, left | Pi pin 19 |
| Pin 3 (output) | row 22, left | 330 Ω resistor |
| Pin 7 (ground) | row 26, left | Ground rail |
| Pin 14 (power) | row 20, right | 5 V rail |
| 330 Ω resistor | b22 to b15 | Level shifter output to LED data |
| LED data wire | c15 | JST-SM data wire |
 
**12 V power**
 
1. The barrel jack adapter splits the LED power adapter into 12 V and ground.
2. The 12 V wire goes through the blade fuse to the first push-in connector, then to the JST-SM 12 V wire.
3. The ground wire goes to the second push-in connector, then to the JST-SM ground wire.
4. A second wire joins that ground connector to the breadboard ground rail. The Pi and the LEDs must share a ground, or the data signal will not work.
5. The capacitor sits between the two push-in connectors, with its negative leg (marked with a stripe) on ground. A reversed capacitor can burst.
 
## Getting Started
 
### Prerequisites
 
- Raspberry Pi with Raspberry Pi OS and network access
- SPI enabled: run `sudo raspi-config`, then choose **Interface Options > SPI**
- An SSH client, such as VS Code with the Remote - SSH extension
 
### Installation
 
1. Connect to the Pi over SSH.
 
2. Install the .NET 10 SDK:
 
   ```bash
   curl -sSL https://dot.net/v1/dotnet-install.sh | bash /dev/stdin --channel 10.0
   ```
 
3. Make the `dotnet` command available:
 
   ```bash
   echo 'export DOTNET_ROOT=$HOME/.dotnet' >> ~/.bashrc
   echo 'export PATH=$PATH:$HOME/.dotnet' >> ~/.bashrc
   source ~/.bashrc
   ```
    
4. Clone the project and restore its packages, including `Iot.Device.Bindings`:
 
   ```bash
   git clone https://github.com/Maksimas-Volodascik/LedProject.git
   cd LedProject
   dotnet restore
   ```

 
### Running
 
From the folder that contains the `.csproj` file:
 
```bash
dotnet run
```
 
Press `Ctrl+C` to stop. The LEDs keep showing the last frame until they lose power.
 
## Configuration
 
| Setting | File | Description |
| --- | --- | --- |
| Working hours | `Program.cs` | 12:00 to 01:00 by default (noon to 1 a.m.), in the Pi's local time |
| `LedLayout` | `Program.cs` | Number of LEDs in each ring of the tree, from bottom to top |
| `MaxBrightness` | `LedComponents/LedStrip.cs` | Brightness limit from 0 to 1, `0.09` by default |
| `SwitchDuration` | Each effect | How long the effect runs, in **seconds** |
| `WaitDuration` | Each effect | How often the effect updates, in **milliseconds** |

**Set `LedLayout` for your own tree.** The default is 11 rings with 350 LEDs in total:
 
```csharp
new LedLayout([50, 48, 47, 38, 41, 33, 28, 25, 21, 15, 4]);
```
 
A higher `MaxBrightness` draws more current. Check that your power adapter, fuse and wires can handle it before raising it.
 
## Adding a New Effect or Palette
 
**Effect:** create a class that implements the `IEffect` interface, then add an instance of it to the `effects` array in `Program.cs`.
 
**Palette:** Render receives color palette that is randomly picked each `SwitchDuration` cycle
 
## Troubleshooting
 
**No LEDs turn on**
 
1. Measure the voltage at the start of the first string. It should be about 12 V.
2. If there is no voltage, check the fuse and the power adapter.
3. If there is 12 V, check the data wire and the shared ground.
4. Check that the current time is within the working hours.
 
**LEDs flicker or show the wrong colors**
 
1. Measure the voltage at the end of the last string while the LEDs are on. A large drop means the strings need more power.
2. Check the length and connections of the data wire.
 
A multimeter can show that the data line is active, because its reading changes slightly. It cannot show whether the data is correct.
 
