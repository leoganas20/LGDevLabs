# LGDevLabs website

Business website for LGDevLabs, built with Blazor WebAssembly on .NET 11.

Pages: Home, Services, Clients, Pricing and Contact.

## Run it locally

```bash
cd LGDevLabs.Web
dotnet run
```

Then open the address shown in the terminal.

## Edit the content

All text for services, packages and FAQs is in `LGDevLabs.Web/Data/SiteData.cs`.

**Set your prices:** in `SiteData.cs`, each package in `Packages` has `null` as its price, which shows "Price by written quote". Replace `null` with your real starting price, for example `"$499"`. Custom packages have `null` as their timeline too, so none is shown until you agree one in the quote.

## Photos

Stock photos from StockSnap, public domain (CC0), no credit required. They show models, not LGDevLabs clients or staff.

- `hero.jpg`: https://stocksnap.io/photo/woman-laptop-C7ARZC9TPU
- `need-website.jpg`: https://stocksnap.io/photo/barista-pourover-6B1SUAYDO1
- `need-system.jpg`: https://stocksnap.io/photo/team-meeting-VQXYE2ZEHC
- `need-app.jpg`: https://stocksnap.io/photo/woman-laptop-TSVQYTBDPE
- `preview.jpg`: https://stocksnap.io/photo/writing-papers-Y01VDYAX63
- `example-latte.jpg`: https://stocksnap.io/photo/barista-latte-UURYRCF9I6
- `group-build.jpg`: https://stocksnap.io/photo/barista-pouring-MD4L58LL1E
- `group-design.jpg`: https://stocksnap.io/photo/office-work-42H3JH8QI5
- `group-modernize.jpg`: https://stocksnap.io/photo/laptops-macbook-568E3E34AE

## Client work

`client-clara-desktop.jpg` and `client-clara-phone.jpg` are screenshots of https://clarastudiolounge.com/, taken 2026-12-18. Take new ones if that site changes.

To show projects in progress on the Clients page, add them to `OngoingClients` in `SiteData.cs`. The section is hidden while the list is empty.

## Search engines

Each page sets its own title and description with `<Seo ... />` at the top of its `.razor` file. After publishing, `tools/Prerender` runs the pages and saves each one as finished HTML, so Google, link previews and AI assistants can read them without running the app. It also writes `404.html` and `sitemap.xml`. New pages are included by themselves.

To try it locally:

```bash
dotnet publish LGDevLabs.Web -c Release -o release
dotnet run --project tools/Prerender -- release/wwwroot
```

`wwwroot/llms.txt` is a short summary for AI assistants, written by hand. Update it when services or packages change.

## Deploy

Every push to `main` deploys to two places while the site moves from Netlify to GitHub Pages.

**GitHub Pages:** `.github/workflows/deploy.yml` builds the site and publishes it to the `gh-pages` branch. The repository must be public on a free GitHub plan. In Settings > Pages, deploy from the `gh-pages` branch, `/ (root)`. `wwwroot/CNAME` sets the domain.

**Netlify:** settings are in `netlify.toml`. Delete that file once `lgdevlabs.com` points to GitHub Pages and the Netlify project is removed.

## Contact form

The form sends through [Web3Forms](https://web3forms.com), which emails each message to the address on the account. The access key is `AccessKey` in `wwwroot/appsettings.json`. That file is downloaded by every visitor's browser, so never put passwords or private keys in it. A Web3Forms access key is fine there: it is meant to be public. Each key delivers to one address. To receive messages elsewhere, create a key for that address and replace `AccessKey`.

The form has an "I am human" box (hCaptcha) to stop spam. It only protects the form once hCaptcha is switched on as the spam protection for that form in the Web3Forms dashboard. The site key in `SiteData.cs` is the public one Web3Forms gives to free accounts.
