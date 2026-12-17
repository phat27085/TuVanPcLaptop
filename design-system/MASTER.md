# Design System Master — TuVanPcLaptop

> Tài liệu hệ thống thiết kế giao diện (Design System) cho ứng dụng **TuVanPcLaptop** (ASP.NET Core MVC + Bootstrap 5 + SQL Server + Hybrid Bright Modern & 16-bit Pixel Art).

## 1. Visual Direction & Product Identity
- **Product Type:** Student Hardware Advisory & Interactive PC Builder (Vietnamese First-Year University Students).
- **Style:** Bright Modern Tech Storefront (ThinkPro / Apple Store) paired with crisp 16-bit Pixel Art accents (`shape-rendering="crispEdges"`).
- **Primary Goals:** Eliminate hardware specification anxiety, highlight key compatibility/value signals instantly, and keep product photography clean and undistorted.

## 2. Color & Elevation Tokens (`wwwroot/css/site.css`)
| Token | Value | Usage |
|---|---|---|
| `--sta-primary` | `#4f46e5` (Indigo 600) | Primary CTAs, active nav states, step badges, focus rings |
| `--sta-primary-dark` | `#4338ca` (Indigo 700) | Hover states, high-contrast link chips |
| `--sta-accent` | `#06b6d4` (Cyan 500) | Gradient secondary stop, PC Builder accents |
| `--sta-navy` | `#0f172a` (Slate 900) | Primary headings & body text (`>= 14:1` contrast on `#fff`) |
| `--sta-bg` | `#f6f8fc` | Page canvas with subtle radial Indigo/Cyan mesh |
| `--sta-surface` | `#ffffff` | Clean primary card & product frame surface |
| `--sta-surface-subtle` | `#f8fafc` | Secondary input groups, speech bubbles, spec panels |
| `--sta-card-border` | `#e2e8f0` (Slate 200) | Subtle 1px card & input borders |
| `--sta-shadow-sm` | `0 2px 8px rgba(15, 23, 42, 0.04), 0 1px 2px rgba(15, 23, 42, 0.03)` | Default resting card elevation |
| `--sta-shadow-md` | `0 10px 26px rgba(15, 23, 42, 0.06), 0 2px 6px rgba(15, 23, 42, 0.04)` | Hero cards, sticky panels, floating bars |
| `--sta-shadow-hover` | `0 16px 34px rgba(79, 70, 229, 0.11), 0 4px 10px rgba(15, 23, 42, 0.05)` | Interactive card hover lift |
| Status Success | `#dcfce7` / `#166534` | `Chạy mượt`, compatible 100%, Compare winner highlight |
| Status Warning | `#fef9c3` / `#854d0e` | `Chạy cơ bản`, Bottleneck / RAM soldered warning |
| Status Danger | `#fee2e2` / `#991b1b` | `Không khuyến nghị`, PSU wattage / Socket conflict |

## 3. Typography & Vietnamese Diacritic Rules
- **Primary UI Font:** `'Be Vietnam Pro', system-ui, -apple-system, sans-serif` (Weights: 400, 500, 600, 700, 800).
- **Pixel Accent Font:** `'Silkscreen', monospace` — **STRICTLY** reserved for ASCII-only badges (e.g., `PIXEL PC VISUALIZER`). Never use `Silkscreen` on Vietnamese strings with diacritics.
- **Price Numeric Alignment:** Use `.price-tabular` (`font-variant-numeric: tabular-nums`) for all VNĐ prices and comparison metrics.
- **Hierarchy:**
  - Hero Display: `clamp(1.85rem, 3vw, 2.75rem)`, `font-weight: 800`, `line-height: 1.2`.
  - Section Heading: `1.25rem–1.5rem`, `font-weight: 700`.
  - Body / Card Copy: `0.9rem–1rem`, `line-height: 1.55`.
  - Spec Chips / Badges: `>= 0.75rem` (`12px`), `font-weight: 500–600`.

## 4. Layout, Spacing, Components & Admin Alignment
- **Sticky Frosted Navbar:** `.sta-navbar` (`rgba(255,255,255,0.86)` + `backdrop-filter: blur(14px)`), intensifying shadow when `.is-scrolled` is active (`window.scrollY > 12`). Sticky sidebars/visualizers below it MUST use `top: 5rem`.
- **Segmented Pill Tabs & Profile:** Use `.sta-pill-tabs` and `.sta-profile-hero` on `/Account/Profile`.
- **Custom Range Sliders & Software Tiles:** Style `input[type="range"].form-range` with `--sta-primary` thumb/track accents and `.software-check-tile` for clear selected states.
- **Floating Compare Dock & Overlay Clearance:** `.compare-floating-bar` uses glassmorphism dock styling; `main` reserves `padding-bottom: 5.5rem` on screen media so `#aiChatToggleBtn` never overlaps card action buttons.
- **Admin Alignment:** `Areas/Admin` shares `~/css/site.css` tokens, Slate-900 sidebar with Indigo active pill, and Toast notifications.
- **Product Photo Containers:** Clean `#ffffff` frame, `aspect-ratio: 4 / 3`, `object-fit: contain`, `padding: 0.75rem`, with `onerror` SVG fallback so real hardware photos never crop or stretch.
- **Table Alignment:** Multi-column comparison headers (`Compare.cshtml`) MUST align to top (`vertical-align: top`) with a fixed `min-height: 2.6rem` title slot so thumbnails and CTA buttons align horizontally across 1-line and 2-line model names.

## 5. Accessibility & Interaction Checklist (`ui-ux-pro-max` Priority 1–3)
- Visible keyboard focus rings (`:focus-visible { outline: 2px solid #4f46e5; outline-offset: 2px; }`).
- Minimum `4.5:1` text contrast on all buttons, badges, and muted helper text.
- Respect `@media (prefers-reduced-motion: reduce)` for card hover lifts and transitions.
- Never duplicate native `<select>` carets (`appearance: none` + single Bootstrap chevron).
- Never block content with `alert()` — use non-blocking Bootstrap Toasts (`window.showToast`).
