# 🧮 Modern Calculator - เครื่องคิดเลขทันสมัย

เครื่องคิดเลขที่สวยงามและทรงพลัง สร้างด้วย **Avalonia** และ **Material Design** โดยใช้สถาปัตยกรรม **MVVM** ที่มีความซับซ้อน

---

## 📋 สารบัญ

- [คุณสมบัติ](#-คุณสมบัติ)
- [โครงสร้างโปรเจกต์](#-โครงสร้างโปรเจกต์)
- [หน้าที่ของแต่ละไฟล์](#-หน้าที่ของแต่ละไฟล์)
- [กระบวนการทำงาน](#-กระบวนการทำงาน)
- [การติดตั้ง](#-การติดตั้ง)
- [วิธีใช้](#-วิธีใช้)
- [สถาปัตยกรรม](#-สถาปัตยกรรม)

---

## ✨ คุณสมบัติ

### การคำนวณพื้นฐาน
- ✅ **บวก** (+) - เช่น `5 + 3 = 8`
- ✅ **ลบ** (−) - เช่น `10 - 2 = 8`
- ✅ **คูณ** (×) - เช่น `6 × 7 = 42`
- ✅ **หาร** (÷) - เช่น `20 ÷ 4 = 5`

### ฟังก์ชันพิเศษ
- 🔄 **ขึ้น-ลง** (±) - เปลี่ยนเครื่องหมายตัวเลข
- % **เปอร์เซนต์** - คำนวณเปอร์เซนต์
- ← **ลบย้อนหลัง** (Backspace) - ลบตัวเลขหลังสุด
- **C** - ล้างทั้งหมด

### การออกแบบ
- 🌙 **Dark Theme** - ธีมเข้มที่ใจดี
- 🎨 **Material Design** - ดีไซน์สมัยใหม่
- 📱 **Responsive** - ตอบสนองต่อการใช้งาน
- ✨ **Modern UI** - ปุ่มมีเงา, มุมโค้ง, สีสันสวยงาม

---

## 📁 โครงสร้างโปรเจกต์

```
MyModernApp/
│
├── 📂 Models/
│   └── CalculatorModel.cs           ← ตรรมชาติของการคำนวณ (Business Logic)
│
├── 📂 ViewModels/
│   ├── CalculatorViewModel.cs       ← จัดการสถานะและคำสั่ง (MVVM Pattern)
│   ├── MainWindowViewModel.cs       ← จัดการหน้าต่างหลัก
│   └── ViewModelBase.cs             ← Base class สำหรับทั้งหมด
│
├── 📂 Views/
│   ├── CalculatorView.axaml         ← ตัวหน้าปัตตาเลี่ยน (UI Design)
│   ├── CalculatorView.axaml.cs      ← Code-behind
│   ├── MainWindow.axaml             ← หน้าต่างหลัก
│   ├── MainWindow.axaml.cs          ← Code-behind
│   └── ViewLocator.cs               ← Auto-discovery ของ View
│
├── 📄 App.axaml                     ← แอปพลิเคชันหลัก
├── 📄 App.axaml.cs                  ← Startup logic
├── 📄 Program.cs                    ← Entry point
│
├── 📄 MyModernApp.csproj            ← โปรเจกต์ configuration
├── 📄 MyModernApp.sln               ← Solution file
└── 📄 README.md                     ← ไฟล์นี้
```

---

## 🔍 หน้าที่ของแต่ละไฟล์

### 1. **Models/CalculatorModel.cs** - ❤️ หัวใจของการคำนวณ

**หน้าที่:** เก็บ **ตรรมชาติของการคำนวณ** (Business Logic) - ไม่เกี่ยวกับ UI เลย

**ข้อมูลที่เก็บ:**
```csharp
private decimal _previousValue = 0;      // เลขตัวแรก (เช่น 5 ใน "5 + 3")
private decimal _currentValue = 0;       // เลขตัวที่สอง (เช่น 3 ใน "5 + 3")
private string? _currentOperation = null; // ตัวดำเนินการ (+, -, *, /)
private bool _isNewNumber = true;        // ว่าต้องเริ่มเลขใหม่หรือไม่
```

**ฟังก์ชันสำคัญ:**

| ฟังก์ชัน | หน้าที่ | ตัวอย่าง |
|---------|--------|---------|
| `SetOperation("+")` | เก็บเลขแรกและตัวดำเนินการ | `5` + → _previousValue=5, _operation="+" |
| `Calculate()` | ทำการคำนวณจริง | 5 + 3 = 8 |
| `Clear()` | เคลียร์ทั้งหมด | C → รีเซ็ต |
| `Backspace()` | ลบตัวเลขท้ายสุด | 123 ← → 12 |
| `ToggleSign()` | เปลี่ยนเครื่องหมาย | 5 ± → -5 |

---

### 2. **ViewModels/CalculatorViewModel.cs** - 🎮 ควบคุมการทำงาน

**หน้าที่:** **เชื่อมโยง UI กับ Model** - จัดการสถานะและคำสั่ง

**ข้อมูลที่เก็บ:**
```csharp
private readonly CalculatorModel _model;        // เชื่อมกับ Model
private string _displayValue = "0";             // ค่าที่แสดงบนจอ
private string? _currentOperation = null;      // แสดงตัวดำเนินการ
private bool _shouldClearDisplay = true;       // ว่าต้องเคลียร์หรือไม่
```

**RelayCommand (คำสั่งที่ผูกกับปุ่ม):**

#### **Digit Commands** - เมื่อกดปุ่มตัวเลข 0-9
```csharp
[RelayCommand]
private void Digit5() => OnDigitPressed("5");

ตัวอย่าง: 5 → 3
- ครั้งแรก: DisplayValue = "5"
- ครั้งที่สอง: DisplayValue = "53"
```

#### **Operation Commands** - เมื่อกด +, -, *, /
```csharp
[RelayCommand]
private void Plus() => OnOperationPressed("+");

ขั้นตอน: 5 + 3 =
1. กด 5 → DisplayValue = "5"
2. กด + → Model._previousValue = 5, _currentOperation = "+"
3. กด 3 → DisplayValue = "3"
4. กด = → คำนวณผล = 8
```

#### **Equals Command** - เมื่อกด =
```csharp
[RelayCommand]
private void Equals() => OnEqualsPressed();

ทำการคำนวณ:
- อ่าน: previous = 5, current = 3, operation = "+"
- คำนวณ: result = 5 + 3 = 8
- แสดง: DisplayValue = "8"
```

#### **Special Commands**
- `Clear()` - ล้างทั้งหมด (C)
- `Backspace()` - ลบย้อนหลัง (←)
- `ToggleSign()` - เปลี่ยนเครื่องหมาย (±)
- `Percentage()` - คำนวณเปอร์เซนต์ (%)
- `Decimal()` - เพิ่มจุดทศนิยม (.)

---

### 3. **Views/CalculatorView.xaml** - 🎨 ตัวหน้าปัตตาเลี่ยน

**หน้าที่:** **ออกแบบ UI** - สิ่งที่ผู้ใช้มองเห็น

**โครงสร้าง:**

```
┌─────────────────────────────────┐
│   Modern Calculator             │
├─────────────────────────────────┤
│                               0 │  ← หน้าจอแสดงผล
├─────────────────────────────────┤
│ [C]  [←]  [%]  [÷]             │
│ [7]  [8]  [9]  [×]             │
│ [4]  [5]  [6]  [−]             │
│ [1]  [2]  [3]  [+]             │
│ [0]  [.]  [±]  [=]             │
└─────────────────────────────────┘
```

**การผูกข้อมูล (Data Binding):**
```xml
<!-- เมื่อ ViewModel.DisplayValue เปลี่ยน → TextBlock อัปเดตโดยอัตโนมัติ -->
<TextBlock Text="{Binding DisplayValue}" FontSize="56" FontWeight="Bold" />

<!-- เมื่อกด Button → เรียก Command ใน ViewModel -->
<Button Command="{Binding Digit5Command}" Content="5" />
<Button Command="{Binding EqualsCommand}" Content="=" />
```

**สี Theme Material:**
- 🌙 Dark Background: `#121212`
- 💜 Primary Color: `#BB86FC` (Purple)
- 🟢 Secondary Color: `#34C759` (Green) - ปุ่ม =
- 🔴 Error Color: `#FF3B30` (Red) - ปุ่ม C
- ⚫ Button Color: `#2C2C2E` (Dark Gray) - ตัวเลข

---

### 4. **ViewModels/MainWindowViewModel.cs** - 🪟 หน้าต่างหลัก

**หน้าที่:** **เชื่อมโยง CalculatorViewModel กับ MainWindow**

```csharp
public partial class MainWindowViewModel : ViewModelBase
{
    private readonly CalculatorViewModel _calculatorViewModel = new();
    
    // ให้ View เข้าถึง CalculatorViewModel
    public CalculatorViewModel CalculatorViewModel => _calculatorViewModel;
}
```

---

### 5. **Views/MainWindow.axaml** - ✅ หน้าต่างหลัก

**หน้าที่:** **โครงสร้างหลักของแอป**

```xml
<Window DataContext="{vm:MainWindowViewModel}">
    <!-- แสดง CalculatorView ที่เชื่อมกับ CalculatorViewModel -->
    <CalculatorView DataContext="{Binding CalculatorViewModel}" />
</Window>
```

---

## 🔄 กระบวนการทำงาน

### ตัวอย่าง: **5 + 3 = 8**

```
┌─────────────────────────────────────────────────────────┐
│ USER INTERFACE - กด 5                                   │
└─────────────────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────────────────┐
│ CalculatorViewModel.Digit5Command                       │
│   OnDigitPressed("5")                                   │
│   DisplayValue = "5"                                    │
│   _shouldClearDisplay = false                           │
└─────────────────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────────────────┐
│ View: แสดง "5" บนจอ                                    │
└─────────────────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────────────────┐
│ USER INTERFACE - กด +                                   │
└─────────────────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────────────────┐
│ CalculatorViewModel.PlusCommand                         │
│   OnOperationPressed("+")                               │
│   CalculatorModel._previousValue = 5                    │
│   CalculatorModel._currentOperation = "+"               │
│   CurrentOperation = "+"                                │
│   _shouldClearDisplay = true                            │
└─────────────────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────────────────┐
│ View: แสดง "+" บนหน้าจอตัวบ่งชี้                       │
└─────────────────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────────────────┐
│ USER INTERFACE - กด 3                                   │
└─────────────────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────────────────┐
│ CalculatorViewModel.Digit3Command                       │
│   OnDigitPressed("3")                                   │
│   DisplayValue = "3"                                    │
└─────────────────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────────────────┐
│ View: แสดง "3" บนจอ                                    │
└─────────────────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────────────────┐
│ USER INTERFACE - กด =                                   │
└─────────────────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────────────────┐
│ CalculatorViewModel.EqualsCommand                       │
│   OnEqualsPressed()                                     │
│   currentNum = 3 (จาก DisplayValue)                     │
│   previousNum = 5 (จาก Model)                           │
│   result = 5 + 3 = 8                                    │
│   DisplayValue = "8"                                    │
│   CurrentOperation = null                               │
└─────────────────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────────────────┐
│ View: แสดง "8" บนจอ ✓                                  │
└─────────────────────────────────────────────────────────┘
```

---

## 📊 แผนภาพการส่งค่า

```
┌──────────────────────────────────────────────────────────┐
│                  USER INTERFACE                          │
│                  (CalculatorView.xaml)                   │
│                                                          │
│  [7] [8] [9] [÷]      TextBlock: "5"                   │
│  [4] [5] [6] [×]      TextBlock: "+"                   │
│  [1] [2] [3] [−]                                        │
│  [0] [.] [±] [+]                                        │
│              [=]                                        │
└──────────────────────────────────────────────────────────┘
         ↓ Command Binding    ↑ Property Binding
┌──────────────────────────────────────────────────────────┐
│              CalculatorViewModel                         │
│                                                          │
│  Properties:                                            │
│  • DisplayValue = "8"                                   │
│  • CurrentOperation = null                              │
│                                                          │
│  Commands:                                              │
│  • Digit0Command, Digit1Command, ... Digit9Command     │
│  • PlusCommand, MinusCommand, MultiplyCommand, etc.    │
│  • EqualsCommand, ClearCommand                         │
└──────────────────────────────────────────────────────────┘
         ↓ ส่งข้อมูลไป         ↑ อ่านข้อมูลจาก
┌──────────────────────────────────────────────────────────┐
│               CalculatorModel                            │
│                                                          │
│  _previousValue = 5                                     │
│  _currentValue = 3                                      │
│  _currentOperation = "+"                                │
│                                                          │
│  Public Methods:                                        │
│  • SetOperation("+")                                    │
│  • Calculate()  → result = 5 + 3 = 8                   │
│  • Clear(), Backspace(), ToggleSign()                  │
└──────────────────────────────────────────────────────────┘
```

---

## 💻 การติดตั้ง

### ข้อกำหนด
- **.NET 9.0** หรือใหม่กว่า
- **Visual Studio Code** หรือ **Visual Studio**
- **Avalonia UI** framework

### ขั้นตอนการติดตั้ง

#### 1. Clone หรือ Download โปรเจกต์
```bash
git clone <repository-url>
cd MyModernApp
```

#### 2. Restore NuGet packages
```bash
dotnet restore
```

#### 3. Build โปรเจกต์
```bash
dotnet build
```

#### 4. Run แอปพลิเคชัน
```bash
dotnet run
```

---

## 📖 วิธีใช้

### การคำนวณพื้นฐาน

#### 1. **บวก**
```
5 + 3 =
ผลลัพธ์: 8
```

#### 2. **ลบ**
```
10 - 2 =
ผลลัพธ์: 8
```

#### 3. **คูณ**
```
6 × 7 =
ผลลัพธ์: 42
```

#### 4. **หาร**
```
20 ÷ 4 =
ผลลัพธ์: 5
```

### ฟังก์ชันพิเศษ

#### 5. **เปอร์เซนต์**
```
100 + 50% =
ผลลัพธ์: 150 (100 + 50% ของ 100)
```

#### 6. **เปลี่ยนเครื่องหมาย (±)**
```
5 ±
ผลลัพธ์: -5
```

#### 7. **ลบย้อนหลัง (←)**
```
123 ← ← 
ผลลัพธ์: 1 (ลบ 3 และ 2)
```

#### 8. **จุดทศนิยม**
```
3.14 + 2.86 =
ผลลัพธ์: 6
```

#### 9. **ล้างทั้งหมด (C)**
```
5 + 3 C
ผลลัพธ์: 0 (เคลียร์ทั้งหมด)
```

---

## 🏗️ สถาปัตยกรรม

### Pattern: **MVVM** (Model-View-ViewModel)

```
┌─────────────────────────────────────────────────────────┐
│                      MVVM Pattern                        │
├─────────────────────────────────────────────────────────┤
│                                                          │
│  Model (CalculatorModel)                               │
│  ├─ เก็บตรรมชาติของการคำนวณ                            │
│  ├─ ไม่รู้เรื่อง UI เลย                                 │
│  └─ สามารถทดสอบได้ง่าย (Unit Test)                     │
│                                                          │
│  View (CalculatorView.xaml)                            │
│  ├─ ออกแบบ UI เท่านั้น                                  │
│  ├─ ไม่มี business logic                               │
│  └─ ผูกข้อมูลกับ ViewModel                              │
│                                                          │
│  ViewModel (CalculatorViewModel)                       │
│  ├─ เชื่อมโยง View ↔ Model                             │
│  ├─ จัดการสถานะ (State Management)                     │
│  ├─ สร้าง Command สำหรับ View                           │
│  └─ ทำให้ View และ Model ไม่รู้จักกัน                  │
│                                                          │
└─────────────────────────────────────────────────────────┘
```

### ข้อดีของ MVVM
✅ **Separation of Concerns** - แต่ละส่วนมีหน้าที่ชัดเจน
✅ **Testability** - สามารถทดสอบ Model แยกจาก UI
✅ **Reusability** - CalculatorView สามารถนำไปใช้ที่อื่นได้
✅ **Maintainability** - แก้ไขได้ง่ายและเข้าใจได้ดี
✅ **Scalability** - ขยายฟีเจอร์ได้ง่าย

---

## 📦 Dependencies

```xml
<ItemGroup>
    <PackageReference Include="Avalonia" Version="11.3.6" />
    <PackageReference Include="Avalonia.Desktop" Version="11.3.6" />
    <PackageReference Include="Avalonia.Themes.Fluent" Version="11.3.6" />
    <PackageReference Include="Avalonia.Fonts.Inter" Version="11.3.6" />
    <PackageReference Include="CommunityToolkit.Mvvm" Version="8.2.1" />
    <PackageReference Include="Material.Avalonia" Version="3.13.2" />
</ItemGroup>
```

---

## 🧪 การทดสอบ

### ทดสอบการคำนวณ

```csharp
// สามารถทดสอบ Model ได้โดยตรง
var model = new CalculatorModel();

// Test บวก
model.PreviousValue = 5;
model.CurrentValue = 3;
model.CurrentOperation = "+";
model.Calculate();
Assert.Equal(8, model.CurrentValue);

// Test ลบ
model.Clear();
model.PreviousValue = 10;
model.CurrentValue = 2;
model.CurrentOperation = "-";
model.Calculate();
Assert.Equal(8, model.CurrentValue);
```

---

## 🔧 Troubleshooting

### ปัญหา: ปุ่ม = ไม่แสดงผล

**วิธีแก้:**
1. ตรวจสอบว่าได้กด operation (+, -, *, /) แล้ว
2. ตรวจสอบว่ากด = หลังจากใส่ตัวเลขที่สอง
3. Rebuild โปรเจกต์: `dotnet clean && dotnet build`

### ปัญหา: ไม่สามารถ Run ได้

**วิธีแก้:**
```bash
# ลบ build artifacts
rm -r bin obj

# Restore packages
dotnet restore

# Build ใหม่
dotnet build

# Run
dotnet run
```

---

## 📝 License

โปรเจกต์นี้เป็นตัวอย่างการเรียนรู้ (Educational Project)

---

## 👨‍💻 ผู้พัฒนา

สร้างด้วย ❤️ โดยใช้ **Avalonia UI** และ **MVVM Pattern**

---

## 🌟 Features อื่น ๆ ที่อาจเพิ่มในอนาคต

- 📊 **History** - เก็บประวัติการคำนวณ
- 🌐 **Multiple Themes** - Light/Dark/Custom themes
- 💾 **Save/Load** - บันทึกผลลัพธ์
- 📱 **Responsive Design** - ทำงานบนอุปกรณ์ต่างขนาด
- 🔧 **Advanced Functions** - sin, cos, sqrt, etc.

---

**สร้างเมื่อ:** October 24, 2025
**เวอร์ชัน:** 1.0.0
**สถาบัติ:** ทำงานแล้ว ✓


## 📁 โครงสร้างไฟล์และหน้าที่

```
MyModernApp/
├── Models/
│   └── CalculatorModel.cs          ← ตรรมชาติของการคำนวณ (Business Logic)
├── ViewModels/
│   ├── CalculatorViewModel.cs      ← จัดการสถานะและคำสั่ง (MVVM Logic)
│   └── MainWindowViewModel.cs      ← จัดการหน้าต่างหลัก
├── Views/
│   ├── CalculatorView.axaml        ← ตัวหน้าเว็บ (UI Design)
│   ├── CalculatorView.axaml.cs     ← Code-behind สำหรับ View
│   ├── MainWindow.axaml            ← หน้าต่างหลัก
│   └── MainWindow.axaml.cs
└── App.axaml                       ← แอปพลิเคชันหลัก
```

---

## 1️⃣ **CalculatorModel.cs** - ❤️ หัวใจของการคำนวณ

### หน้าที่:
เก็บ **ตรรมชาติของการคำนวณ** (Business Logic) - ไม่เกี่ยวกับ UI เลย

### ข้อมูลที่เก็บ:
```csharp
private decimal _previousValue = 0;      // เลขตัวแรก (เช่น 5 ใน "5 + 3")
private decimal _currentValue = 0;       // เลขตัวที่สอง (เช่น 3 ใน "5 + 3")
private string? _currentOperation = null; // ตัวดำเนินการ (+, -, *, /)
private bool _isNewNumber = true;        // ว่าต้องเริ่มเลขใหม่หรือไม่
```

### ฟังก์ชันสำคัญ:

```csharp
// 1. SetOperation() - เมื่อกด +, -, *, /
public void SetOperation(string operation)
{
    _previousValue = _currentValue;  // เก็บเลขแรก
    _currentValue = 0;                // รีเซ็ตเลขตัวที่สอง
    _currentOperation = operation;    // เก็บตัวดำเนินการ
}

// 2. Calculate() - ทำการคำนวณจริง
public void Calculate()
{
    decimal result = _currentOperation switch
    {
        "+" => _previousValue + _currentValue,   // 5 + 3 = 8
        "-" => _previousValue - _currentValue,   // 10 - 2 = 8
        "*" => _previousValue * _currentValue,   // 6 * 7 = 42
        "/" => _previousValue / _currentValue,   // 20 / 4 = 5
    };
    _currentValue = result;  // เก็บผลลัพธ์
}

// 3. Clear() - เคลียร์ทั้งหมด
public void Clear()
{
    _previousValue = 0;
    _currentValue = 0;
    _currentOperation = null;
}
```

**ตัวอย่าง: การคำนวณ 5 + 3**
```
[5] → _currentValue = 5
[+] → _previousValue = 5, _currentValue = 0, _currentOperation = "+"
[3] → _currentValue = 3
[=] → result = 5 + 3 = 8
```

---

## 2️⃣ **CalculatorViewModel.cs** - 🎮 ควบคุมการทำงาน

### หน้าที่:
**เชื่อมโยง UI กับ Model** - จัดการสถานะและคำสั่ง

### ข้อมูลที่เก็บ:
```csharp
private readonly CalculatorModel _model = new();  // เชื่อมกับ Model
private string _displayValue = "0";               // ค่าที่แสดงบนจอ (UI)
private string? _currentOperation = null;        // แสดงตัวดำเนินการ
private bool _shouldClearDisplay = true;         // ว่าต้องเคลียร์หรือไม่
```

### ฟังก์ชันสำคัญ (RelayCommand):

#### **1. Digit Command** - เมื่อกดปุ่มตัวเลข 0-9
```csharp
[RelayCommand]
private void Digit5() => OnDigitPressed("5");

private void OnDigitPressed(string digit)
{
    if (_shouldClearDisplay)
    {
        DisplayValue = digit;           // เริ่มเลขใหม่
        _shouldClearDisplay = false;
    }
    else
    {
        if (DisplayValue == "0")
            DisplayValue = digit;       // แทนที่ 0
        else
            DisplayValue += digit;      // เพิ่มตัวเลข
    }
}

// กรณี: กด 5 → 3
// ครั้งแรก: DisplayValue = "5"
// ครั้งที่สอง: DisplayValue = "53"
```

#### **2. Operation Command** - เมื่อกด +, -, *, /
```csharp
[RelayCommand]
private void Plus() => OnOperationPressed("+");

private void OnOperationPressed(string operation)
{
    // เก็บเลขแรกลงใน Model
    decimal currentNum = decimal.Parse(DisplayValue);  // = 5
    _model.PreviousValue = currentNum;                // Model: _previousValue = 5
    
    // ตั้งค่าตัวดำเนินการ
    _model.CurrentOperation = operation;  // Model: _currentOperation = "+"
    CurrentOperation = operation;         // UI: แสดง "+"
    
    _shouldClearDisplay = true;           // พร้อมรับเลขตัวถัดไป
}

// ขั้นตอน: 5 + 3 =
// ขั้น 1: กด 5 → DisplayValue = "5"
// ขั้น 2: กด + → Model._previousValue = 5, _currentOperation = "+"
// ขั้น 3: กด 3 → DisplayValue = "3"
// ขั้น 4: กด = → ทำการคำนวณ
```

#### **3. Equals Command** - เมื่อกด =
```csharp
[RelayCommand]
private void Equals() => OnEqualsPressed();

private void OnEqualsPressed()
{
    if (!string.IsNullOrEmpty(_model.CurrentOperation))
    {
        // อ่านค่าจาก UI
        decimal currentNum = decimal.Parse(DisplayValue);  // = 3
        decimal previousNum = _model.PreviousValue;        // = 5
        
        // คำนวณตามตัวดำเนินการ
        decimal result = _model.CurrentOperation switch
        {
            "+" => previousNum + currentNum,  // 5 + 3 = 8
            "-" => previousNum - currentNum,
            "*" => previousNum * currentNum,
            "/" => previousNum / currentNum,
        };
        
        // อัปเดต UI
        DisplayValue = result.ToString();     // แสดง "8" บนจอ
        CurrentOperation = null;              // เคลียร์ตัวดำเนินการ
        _shouldClearDisplay = true;           // พร้อมสำหรับการคำนวณต่อไป
    }
}
```

#### **4. Clear Command** - เมื่อกด C
```csharp
[RelayCommand]
private void Clear() => OnClearPressed();

private void OnClearPressed()
{
    _model.Clear();              // โมเดล: รีเซ็ตทั้งหมด
    DisplayValue = "0";          // UI: แสดง "0"
    CurrentOperation = null;     // UI: เคลียร์ตัวดำเนินการ
    _shouldClearDisplay = true;  // พร้อมสำหรับเลขใหม่
}
```

---

## 3️⃣ **CalculatorView.axaml** - 🎨 ตัวหน้าปัตตาเลี่ยน

### หน้าที่:
**ออกแบบ UI** - สิ่งที่ผู้ใช้มองเห็น

### โครงสร้าง:
```xml
<UserControl>
  <!-- หน้าจอแสดงผล -->
  <Border>
    <Grid>
      <TextBlock Text="{Binding DisplayValue}" />  ← ผูกกับ ViewModel
      <TextBlock Text="{Binding CurrentOperation}" />
    </Grid>
  </Border>
  
  <!-- ปุ่มตัวเลข (0-9) -->
  <Grid ColumnDefinitions="*,*,*,*">
    <Button Command="{Binding Digit7Command}" Content="7" />
    <Button Command="{Binding Digit8Command}" Content="8" />
    <!-- ... -->
  </Grid>
  
  <!-- ปุ่มตัวดำเนินการ -->
  <Button Command="{Binding PlusCommand}" Content="+" />
  <Button Command="{Binding EqualsCommand}" Content="=" />
</UserControl>
```

### การผูกข้อมูล (Data Binding):
```xml
<!-- เมื่อ ViewModel.DisplayValue เปลี่ยน → TextBlock อัปเดตโดยอัตโนมัติ -->
<TextBlock Text="{Binding DisplayValue}" />

<!-- เมื่อกด Button → TriggersCommand → เรียก OnEqualsPressed() -->
<Button Command="{Binding EqualsCommand}" Content="=" />
```

---

## 4️⃣ **MainWindowViewModel.cs** - 🪟 หน้าต่างหลัก

### หน้าที่:
**เชื่อมโยง CalculatorViewModel กับ MainWindow**

```csharp
public partial class MainWindowViewModel : ViewModelBase
{
    private readonly CalculatorViewModel _calculatorViewModel = new();
    
    // ให้ View เข้าถึง Calculator
    public CalculatorViewModel CalculatorViewModel => _calculatorViewModel;
}
```

---

## 5️⃣ **MainWindow.axaml** - ✅ หน้าต่างหลัก

### หน้าที่:
**โครงสร้างหลักของแอป**

```xml
<Window>
  <DataContext>MainWindowViewModel</DataContext>
  
  <!-- แสดง CalculatorView ที่เชื่อมกับ CalculatorViewModel -->
  <CalculatorView DataContext="{Binding CalculatorViewModel}" />
</Window>
```

---

## 🔄 **กระบวนการทำงานทั้งหมด**

### ตัวอย่าง: **5 + 3 = 8**

```
USER INTERFACE (XAML)
    ↓ [กด 5]
    ↓
CalculatorViewModel.Digit5Command
    ↓ DisplayValue = "5"
    ↓
    ├─→ View: แสดง "5" บนจอ
    └─→ ViewModel: _shouldClearDisplay = false

USER INTERFACE (XAML)
    ↓ [กด +]
    ↓
CalculatorViewModel.PlusCommand
    ↓ OnOperationPressed("+")
    ├─→ CalculatorModel._previousValue = 5
    ├─→ CalculatorModel._currentOperation = "+"
    ├─→ ViewModel: CurrentOperation = "+"
    └─→ ViewModel: _shouldClearDisplay = true
    ↓
    └─→ View: แสดง "+" เป็นตัวบ่งชี้

USER INTERFACE (XAML)
    ↓ [กด 3]
    ↓
CalculatorViewModel.Digit3Command
    ↓ DisplayValue = "3"
    ↓
    └─→ View: แสดง "3" บนจอ

USER INTERFACE (XAML)
    ↓ [กด =]
    ↓
CalculatorViewModel.EqualsCommand
    ↓ OnEqualsPressed()
    ├─→ currentNum = 3 (จาก DisplayValue)
    ├─→ previousNum = 5 (จาก Model)
    ├─→ result = 5 + 3 = 8
    ├─→ DisplayValue = "8"
    └─→ CurrentOperation = null
    ↓
    └─→ View: แสดง "8" บนจอ
```

---

## 📊 **แผนภาพการส่งค่า**

```
┌─────────────────────────────────────────────────────────┐
│                    USER INTERFACE                        │
│                  (CalculatorView.xaml)                   │
│                                                          │
│  [7] [8] [9] [÷]     TextBlock: "5"                     │
│  [4] [5] [6] [×]     TextBlock: "+"                     │
│  [1] [2] [3] [−]                                        │
│  [0] [.] [±] [+]                                        │
│              [=]                                         │
└─────────────────────────────────────────────────────────┘
         ↓ Command Binding    ↑ Property Binding
┌─────────────────────────────────────────────────────────┐
│              CalculatorViewModel                         │
│                                                          │
│  • DisplayValue = "8"        (ผูกกับ TextBlock)         │
│  • CurrentOperation = null   (ผูกกับ TextBlock)         │
│  • Digit5Command             (ผูกกับ Button)           │
│  • PlusCommand               (ผูกกับ Button)           │
│  • EqualsCommand             (ผูกกับ Button)           │
└─────────────────────────────────────────────────────────┘
         ↓ ส่งข้อมูลไป         ↑ อ่านข้อมูลจาก
┌─────────────────────────────────────────────────────────┐
│               CalculatorModel                            │
│                                                          │
│  • _previousValue = 5                                   │
│  • _currentValue = 3                                    │
│  • _currentOperation = "+"                              │
│                                                          │
│  Methods:                                               │
│  • SetOperation("+")                                    │
│  • Calculate()  → result = 5 + 3 = 8                   │
│  • Clear()                                              │
└─────────────────────────────────────────────────────────┘
```

---

## 🎯 **สรุปหน้าที่ของแต่ละไฟล์**

| ไฟล์ | หน้าที่ | ตัวอย่าง |
|------|--------|---------|
| **CalculatorModel.cs** | ตรรมชาติของการคำนวณ | `5 + 3 = 8` (คณิตศาสตร์ล้วนๆ) |
| **CalculatorViewModel.cs** | เชื่อมโยง UI ↔ Model | ส่งค่า "5" ไปให้ Model, อ่านผลลัพธ์ "8" มาแสดง |
| **CalculatorView.xaml** | ออกแบบปุ่มและหน้าจอ | ปุ่มตัวเลข, หน้าจอแสดงผล, ปุ่มตัวดำเนินการ |
| **MainWindowViewModel.cs** | เชื่อมโยง View ↔ ViewModel | ให้ MainWindow เข้าถึง CalculatorViewModel |
| **MainWindow.xaml** | หน้าต่างหลัก | โครงสร้างแอป, แสดง CalculatorView |

---

## ✨ **ข้อดีของโครงสร้างนี้**

✅ **Separation of Concerns** - แต่ละส่วนมีหน้าที่ชัดเจน
✅ **Reusable** - CalculatorView สามารถนำไปใช้ที่อื่นได้
✅ **Testable** - สามารถทดสอบ Model แยกจาก UI
✅ **Maintainable** - แก้ไขได้ง่ายและเข้าใจได้ดี
