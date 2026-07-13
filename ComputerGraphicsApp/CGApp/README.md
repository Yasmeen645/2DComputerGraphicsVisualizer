# Computer Graphics – Educational Tool
### C# Windows Forms Application

---

## 🚀 Quick Start

### Prerequisites
- Windows 10 / 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (free download)

### Build & Run

```bash
cd ComputerGraphicsApp
dotnet build
dotnet run
```

Or open `ComputerGraphicsApp.csproj` in **Visual Studio 2022** and press **F5**.

---

## 📁 Project Structure

```
ComputerGraphicsApp/
├── ComputerGraphicsApp.csproj   ← Project file (.NET 8 WinForms)
├── Program.cs                   ← Entry point
├── Algorithms.cs                ← ALL algorithms (pure, no built-ins)
├── CanvasPanel.cs               ← Custom canvas using only SetPixel()
└── MainForm.cs                  ← Full UI (4 tabs)
```

---

## 🧮 Algorithms Implemented (All From Scratch)

### Tab 1 – Line Drawing

#### DDA (Digital Differential Analyzer)
- Calculates slope increments: `xInc = dx/steps`, `yInc = dy/steps`
- Iterates `steps` times, rounding to nearest pixel each step
- **Steps shown:** step number, raw float x/y, rounded pixel coords

#### Bresenham Line
- Uses only **integer arithmetic** – no floating point
- Maintains decision parameter `p`:
  - `p_initial = 2*dy - dx`
  - If `p < 0`: `p += 2*dy` (no y step)
  - If `p ≥ 0`: `p += 2*(dy-dx)`, `y++`
- Handles all octants via slope-swapping and direction flags
- **Steps shown:** step number, current x/y, new decision parameter p, action taken

### Tab 2 – Circle Drawing

#### Bresenham Circle
- Exploits **8-fold symmetry** (plots 8 points per iteration)
- Starting at `(0, r)`, decision parameter `p = 3 - 2r`
  - If `p < 0`: `p += 4x + 6` (stay on y)
  - If `p ≥ 0`: `y--`, `p += 4(x-y) + 10`
- **Steps shown:** octant point (x, y), decision param p, action

### Tab 3 – Ellipse Drawing

#### Midpoint Ellipse
- Split into **two regions** by the slope = -1 boundary
- **Region 1** (|slope| < 1, x-driven):
  - `p1 = ry² - rx²·ry + 0.25·rx²`
  - Increment x; update y when `p1 ≥ 0`
- **Region 2** (|slope| > 1, y-driven):
  - `p2 = ry²(x+0.5)² + rx²(y-1)² - rx²ry²`
  - Decrement y; update x when `p2 ≤ 0`
- **Steps shown:** region, (x, y), decision parameter p1/p2

### Tab 4 – 2D Transformations (manual – no matrix libs)

| Transform   | Formula                                                   |
|-------------|-----------------------------------------------------------|
| Translation | `x' = x + tx`,  `y' = y + ty`                            |
| Rotation    | `x' = x·cosθ − y·sinθ`,  `y' = x·sinθ + y·cosθ`         |
| Scaling     | `x' = x·sx`,  `y' = y·sy`                                |
| Reflection  | Axis X: `(x,−y)` / Y: `(−x,y)` / Y=X: `(y,x)` etc.     |
| Shearing    | `x' = x + shx·y`,  `y' = shy·x + y`                      |

- Original shape drawn in **yellow**, transformed in **cyan**
- **Steps shown:** point index, original (x,y), transformed (x',y'), formula used

---

## 🎨 UI Overview

```
┌─────────────────┬──────────────────────────────────────┐
│  [Lines]        │                                      │
│  [Circle]       │     CANVAS (pixel-by-pixel)          │
│  [Ellipse]      │     Origin = centre, Y-up            │
│  [Transform]    │     Grid: 20px spacing               │
│                 ├──────────────────────────────────────│
│  Input fields   │  STEP-BY-STEP TABLE                  │
│  Algorithm btns │  Step | X | Y | Details/Param        │
│  Clear button   │  (scrollable, colour-coded)          │
└─────────────────┴──────────────────────────────────────┘
```

- **Coordinate system:** Origin at canvas centre, +Y upward
- **Overlay mode:** "Draw Both" draws DDA (blue) then Bresenham (orange) on same canvas so you can visually compare them

---

## 📌 Key Constraints Satisfied

✅ All algorithms implemented **from scratch**  
✅ Drawing uses only `SetPixel()` – no `DrawLine`, `DrawEllipse`, etc.  
✅ No matrix libraries for transformations  
✅ Step-by-step table shows intermediate values for every algorithm  
✅ Separate functions per algorithm with inline comments  
✅ Input fields for all parameters  
✅ One button per algorithm  

---

## 💡 Tips

- Coordinates are **logical** (centred at origin). Range ≈ ±250 pixels.
- For transformations, enter points as: `0,0; 80,0; 80,60; 0,60`
- Rotation angle is in **degrees** (converted to radians internally).
- "Draw Both Lines" overlays DDA and Bresenham so you can spot differences.
