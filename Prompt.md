> Generate the UI as if it will be used by professional accountants working with large financial datasets daily.

## 🎯 پرامپت کامل برای تولید رابط کاربری نرم‌افزار حسابداری (C#)

**Role / Context**

You are a senior C# desktop application UI architect and UX designer specialized in modern accounting software interfaces.
Design and generate a professional, scalable, and modular desktop application UI for a Persian accounting system.

**Technology Stack (Important)**

* Language: C#
* Framework: **WinUI 3** (preferred) or WPF (if needed)
* Architecture: MVVM
* UI style: Modern enterprise accounting software
* High performance and extensible structure
* No backend or database logic for now — ONLY UI and forms

---

## 🧭 General UI Requirements

1. The entire application must be **fully Persian (Farsi)**.
2. Layout must be **Right-To-Left (RTL)**.
3. Use modern flat design (similar to modern ERP/accounting systems).
4. The main window should feel similar to **Microsoft Excel UI**:

   * Ribbon interface
   * Tabs at top
   * Groups of commands with icons
   * Quick access toolbar
   * Status bar at bottom
5. Use clean spacing, modern typography, and professional color palette suitable for accounting software.
6. Every command/button should contain:

   * Icon
   * Persian label
7. Use scalable icon system (Fluent icons or SVG).
8. Dark/Light theme ready structure.

---

## 🧱 Main Layout Structure

Design the main window with these sections:

### 1️⃣ Top Area

* Title bar with program name (Persian)
* Quick Access Toolbar (Save, Refresh, Search, Settings)
* User profile area

### 2️⃣ Ribbon (Main Requirement)

Ribbon should have multiple tabs. Each tab represents a module:

* حسابداری مالی
* بانک و خزانه
* انبار و کنترل موجودی
* خرید و فروش
* کنترل تولید
* حقوق و دستمزد
* دارایی‌های ثابت
* گزارشات
* تنظیمات سیستم

Each tab must contain several grouped actions (buttons with icons).

Example ribbon groups:

#### حسابداری مالی

* سند حسابداری
* دفتر کل
* معین
* تراز آزمایشی
* بستن حساب‌ها

#### بانک و خزانه

* دریافت و پرداخت
* چک‌ها
* مغایرت بانکی

#### انبار و کنترل موجودی

* کارت کالا
* حواله انبار
* رسید انبار
* گردش کالا

#### خرید و فروش

* فاکتور خرید
* فاکتور فروش
* طرف حساب‌ها
* قیمت‌گذاری

#### کنترل تولید

* فرمول تولید
* دستور تولید
* گزارش تولید

#### حقوق و دستمزد

* لیست حقوق
* حکم کارگزینی
* کسورات و مزایا

#### دارایی‌های ثابت

* ثبت دارایی
* استهلاک
* انتقال دارایی

---

### 3️⃣ Main Workspace

* Tabbed document interface (MDI-like)
* Forms open as tabs similar to Excel sheets
* Each form has:

  * Header
  * Toolbar
  * Search panel
  * Data grid placeholder
  * Filters area

---

### 4️⃣ Navigation / Side Panel (Optional but modern)

* Collapsible right-side navigation panel
* Recently opened forms
* Favorites

---

### 5️⃣ Status Bar (Bottom)

* Current user
* Date & time (Persian)
* Fiscal year
* Connection status

---

## 🧩 Forms to Generate (UI only)

Create sample UI forms for:

1. فرم سند حسابداری
2. فرم فاکتور فروش
3. فرم رسید انبار
4. فرم لیست حقوق
5. فرم ثبت دارایی ثابت

Each form should include:

* Persian labels
* Modern input controls
* DataGrid
* Toolbar buttons (جدید، ذخیره، حذف، چاپ، جستجو)
* Proper RTL alignment

---

## 🎨 Visual & UX Guidelines

* Professional ERP-like UI (similar to enterprise accounting software)
* Rounded corners (medium radius)
* Soft shadows
* Smooth animations (subtle)
* Responsive resizing
* High readability for Persian text
* Standard accounting color cues:

  * Green = approved/success
  * Orange = warning
  * Red = delete/error

---

## 🧠 Architecture Requirements

* Use reusable UserControls for ribbon groups
* Separate views per module
* MVVM-ready folder structure:

  * Views
  * ViewModels
  * Controls
  * Resources
* Include sample dummy data for grids

---

## 📦 Output Requirements

Generate:

1. Main Window (Ribbon + Workspace)
2. Ribbon component
3. Sample forms (5 forms)
4. Navigation components
5. Clean, organized project structure

Code must be:

* Production-level UI quality
* Fully commented (comments in Persian)
* Readable and modular
* Easy to expand later into full accounting system

---

## ⭐ بخش مهم (برای گرفتن نتیجه بهتر)

اگر AI مدل توانایی طراحی دارد، اضافه کن:

> Create UI inspired by modern accounting ERP software, combining Microsoft Fluent Design with Excel-like productivity workflow.

---




