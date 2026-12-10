// Uzycie: node test-przecinek.js /sciezka/do/index.html
// Wpisuje w pole dlugosci "25,5", a potem "25.5" (jak uzytkownik z klawiatury),
// klika Start, przewija zegar o 3 s i zapisuje, co widac na ekranie.
const { chromium } = require('playwright');
const plik = process.argv[2];

(async () => {
  const browser = await chromium.launch();
  for (const locale of ['pl-PL', 'en-US']) {
    for (const wpis of ['25,5', '25.5']) {
      const ctx = await browser.newContext({ locale });
      const page = await ctx.newPage();
      await page.clock.install();
      await page.goto('file://' + plik);
      const pole = page.locator('#dlugosc');
      await pole.click();
      await pole.fill('');
      await pole.pressSequentially(wpis);
      const wartoscPola = await pole.inputValue();
      await page.click('#start');
      await page.clock.runFor(3000);
      const czas = await page.textContent('#czas');
      const komunikat = (await page.locator('#komunikat').count()) ? (await page.textContent('#komunikat')).trim() : '';
      const blad = (await page.locator('#blad').count()) ? (await page.textContent('#blad')).trim() : '';
      console.log(JSON.stringify({ locale, wpis, wartoscPola, czasPo3s: czas, komunikat, blad }));
      await ctx.close();
    }
  }
  await browser.close();
})();
