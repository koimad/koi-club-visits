# Koi Club Visits tasks: Create Base Website Template, Landing Page, and Auth Stubs

## Context & Design System
- **Site Name:** Koi Club Visits
- **Domain/Purpose:** A platform for koi enthusiasts and clubs to organize and discover visits to other clubs' ponds.
- **Color Theme (Go Sanke Koi Palette):**
  - **Primary Background / Base:** Crisp Shiroji White (`#FFFFFF` / `#F8F9FA`)
  - **Primary Accent / Brand:** Beni Vermilion Red (`#D9381E` or `#C81D25`)
  - **Text & Contrast Accents:** Sumi Charcoal Black (`#1A1A1A` / `#2B2B2B`)
  - **Subtle Borders / Neutral UI:** Soft Stone Gray (`#E5E7EB`)

## Tasks to Complete

### 1. Global Layout Template
- [x] Create a reusable base layout component/template applied across all pages.
- [x] Add a top header displaying the site title **"Koi Club Visits"** (styled with Go Sanke accents and linking back to the home page).
- [x] Build a top navigation bar below or alongside the title.
- [x] Implement conditional navigation logic for unauthenticated users (default state for now) showing only two links:
  - **Login** (navigates to `/login`)
  - **Register Club** (navigates to `/register`)

### 2. Main Landing Page (`/`)
- [x] Wrap the landing page in the new global layout template.
- [x] Design a clean, professional hero section and overview that communicates the site's purpose: connecting koi clubs and members to schedule and visit other clubs' ponds.
- [x] Apply the Go Sanke color palette consistently across typography, buttons, cards, and call-to-action elements (e.g., a prominent "Register Your Club" CTA button in Beni Red).
- [x] Ensure responsive layout support for both desktop and mobile viewports.

### 3. Placeholder Authentication Pages
- [x] **Login Page (`/login`):**
  - Create the route/page using the global layout template.
  - Leave the main content area blank except for a clear page heading/title: **"Login"**.
- [x] **Club Registration Page (`/register`):**
  - Create the route/page using the global layout template.
  - Leave the main content area blank except for a clear page heading/title: **"Register New Club"**.

## Acceptance Criteria
- All three routes (`/`, `/login`, `/register`) render with the shared header and top navigation bar.
- Clicking "Login" and "Register Club" navigates cleanly between pages without page errors.
- The color scheme clearly reflects Go Sanke koi colors (white, vermilion red, and charcoal black) with accessible contrast ratios.

## 4. Koi variety theme picker

As a visitor, I want to choose a koi theme and see it again when I return using the same browser.

### Theme palettes

| Theme | Background | Heading | Button | Button text | Detail |
| --- | --- | --- | --- | --- | --- |
| Go Sanke (default) | #FFFFFF | #1A1A1A | #C81D25 | #FFFFFF | #D9381E |
| Golden Corn | #FFF9E9 | #392412 | #A63C10 | #FFFFFF | #F5B832 |
| Asagi | #F2F7FB | #152E45 | #24577A | #FFFFFF | #E36B43 |
| Ochiba Shigure | #F6F3EF | #302C29 | #834528 | #FFFFFF | #A4ACAF |
| Yamabuki Ogon | #FFFEF5 | #292713 | #F3CB45 | #292713 | #795900 |
| Ki Utsuri | #18191B | #FFF9E8 | #FFDA35 | #18191B | #303237 |
| Kujaku | #F7F8F9 | #242E36 | #A43E16 | #FFFFFF | #B8C5CE |
| Kin Ginrin Showa | #141820 | #F3F5FA | #F3CD81 | #141820 | #EA483B |
| Goshiki | #F4F4FB | #222743 | #B42235 | #FFFFFF | #69769B |
| Budo Goromo | #FCF7FA | #301B32 | #68294F | #FFFFFF | #BA8CA8 |
| Showa | #101011 | #FFFCF7 | #CF2428 | #FFFFFF | #FFFCF7 |
| Beni Kikokuryu | #EEF1F4 | #15191E | #A62F16 | #FFFFFF | #8796A6 |
| Shusui | #E6F4FC | #142F51 | #17487D | #FFFFFF | #E85A25 |

### Finish and photography

- Kujaku should show a continuous platinum sheen, copper markings and dark scale centres. Echo the sheen in satin silver trim.
- Kin Ginrin Showa should show individual gold and silver scales catching the light over red, white and black markings. Use fine metallic highlights against a dark background.
- Preserve Yamabuki Ogon's metallic gold and Golden Corn's sparkling scales. Limit motion to a subtle button reflection on hover and respect reduced motion.
- Goshiki should feature vivid red over a dark blue-grey net pattern. Budo Goromo should feature grape-coloured markings against white.

### Implementation and acceptance criteria

- [x] Use the thirteen palettes and visual picker with a dedicated image for each theme.
- [x] Include traditional, balanced and Kindai Showa together, showing red and white markings over black. Add metallic Beni Kikokuryu and blue Shusui with dark dorsal scales.
- [x] Add a keyboard-accessible Theme picker to the shared header. Show names and current selection. Keep Login and Register Club accessible on small screens.
- [x] Apply shared CSS variables across all pages, preserving the logo, typography and layout. Serve only the chosen homepage image with appropriate alt text.
- [x] Render the chosen theme in the first server response. Default to Go Sanke for absent, invalid or expired preferences. Set no theme cookie on first visit.
- [x] Use a protected server POST with an allow-listed theme ID and local return path. Support static SSR without JavaScript. Avoid shared cache leakage.
- [x] Explain saving before selection. Save only the chosen non-default theme ID in a first-party, host-only HttpOnly SameSite=Lax cookie with Secure on HTTPS. Lifetime is 180 days from selection, without renewal on page views.
- [x] Provide a free, readily accessible Forget my theme control. Delete the cookie and restore Go Sanke on reset or selection of the default. Stop reading or writing the saved preference after reset until a new choice.
- [x] Audit actual cookies and device storage, publish a footer-linked cookie notice and verify the UK PECR appearance exception conditions against current ICO guidance. Review UK GDPR obligations if personal data is processed. Do not introduce tracking.
- [x] Test all thirteen themes across /, /login and /register, keyboard and mobile layouts, WCAG AA contrast, return visits, reset, blocked cookies, invalid values and expiry. Verify cookie attributes and server-rendered HTML in integration tests.

Guidance: [ICO storage and access exceptions](https://ico.org.uk/for-organisations/direct-marketing-and-privacy-and-electronic-communications/guidance-on-the-use-of-storage-and-access-technologies/what-are-the-exceptions/).
