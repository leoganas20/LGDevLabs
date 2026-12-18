# Professional redesign: implementation plan

**Goal:** the approved redesign in `docs/superpowers/specs/2026-12-18-professional-redesign-design.md`.
**Stack:** existing Blazor WebAssembly app, plain CSS, inline HTML/SVG visuals. No new packages.
**Execution:** inline. No git repository, so the backup folder `../LGDevLabs-Blazor-backup-2026-12-18` replaces commits.

**Constraints:** URLs, work anchors and `contact?type=` links keep working. No invented facts. Visuals labelled as illustrations.

**Review focus:** 320px width without sideways scroll; mobile menu closes after navigation; unset price never shows a placeholder; empty form shows errors; reduced motion shows the finished visual.

- [x] 1. Data: `Service.Group`, nullable `Package.Price`, `WeekPlan.Span`; drop `Featured`. Check: build.
- [x] 2. Visuals: `InspectionVisual` (dashboard and phone), `ProjectVisual(Slug)` (leave, licensing, documents). Check: screenshots.
- [x] 3. Shared: stylesheet, fonts, header, footer, contact prompt. Check: 1360 and 390px.
- [x] 4. Pages: Home, Services, Work, Pricing, Contact. Check: screenshots of each at both widths.
- [x] 5. Verify review focus in a real browser, Release publish, update README price instructions.
