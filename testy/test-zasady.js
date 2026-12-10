// Uzycie: node test-zasady.js /sciezka/do/index.html
// Sprawdza siedem zasad minutnika w prawdziwej przegladarce (Chromium),
// z zegarem przewijanym przez Playwright (page.clock).
const { chromium } = require('playwright');
const plik = process.argv[2];

async function nowaStrona(browser) {
  const ctx = await browser.newContext({ locale: 'pl-PL' });
  const page = await ctx.newPage();
  await page.clock.install();
  await page.goto('file://' + plik);
  // zatrzymaj zegar strony, zeby czas plynal tylko wtedy, gdy test go przewija
  const t = await page.evaluate(() => Date.now());
  await page.clock.pauseAt(t + 1000);
  return { ctx, page };
}
async function wpisz(page, tekst) {
  const pole = page.locator('#dlugosc');
  await pole.fill('');
  if (tekst) await pole.pressSequentially(tekst);
}
const txt = async (page, sel) => ((await page.locator(sel).count()) ? (await page.textContent(sel)).trim() : '');
const wynik = (nr, ok, opis) => console.log(`Zasada ${nr}: ${ok ? 'OK ' : 'ZLE'}  ${opis}`);

(async () => {
  const browser = await chromium.launch();

  { // 1. przecinek i kropka
    const r = [];
    for (const w of ['25,5', '25.5']) {
      const { ctx, page } = await nowaStrona(browser);
      await wpisz(page, w); await page.click('#start'); await page.clock.runFor(3000);
      r.push(await txt(page, '#czas')); await ctx.close();
    }
    wynik(1, r[0] === '25:27' && r[1] === '25:27', `25,5 -> ${r[0]}, 25.5 -> ${r[1]} (oczekiwane 25:27)`);
  }

  { // 2. zla dlugosc nie startuje
    const zle = [];
    for (const w of ['', '0', '-5', 'abc', '200', '1,2,3']) {
      const { ctx, page } = await nowaStrona(browser);
      const przed = await txt(page, '#czas');
      await wpisz(page, w); await page.click('#start'); await page.clock.runFor(2000);
      const po = await txt(page, '#czas'); const blad = await txt(page, '#blad');
      if (po !== przed || !blad) zle.push(`"${w}" -> czas ${po}, blad "${blad}"`);
      await ctx.close();
    }
    wynik(2, zle.length === 0, zle.length ? zle.join('; ') : 'puste, 0, -5, abc, 200, 1,2,3: brak startu i komunikat');
  }

  { // 3. format MM:SS
    const { ctx, page } = await nowaStrona(browser);
    await wpisz(page, '1,05'); await page.click('#start'); await page.clock.runFor(1000);
    const c = await txt(page, '#czas'); await ctx.close();
    wynik(3, c === '01:02', `1,05 min po 1 s -> ${c} (oczekiwane 01:02)`);
  }

  { // 4. liczy od zegara, nie od tykniec (np. karta w tle)
    const { ctx, page } = await nowaStrona(browser);
    await wpisz(page, '1'); await page.click('#start');
    const teraz = await page.evaluate(() => Date.now());
    await page.clock.setSystemTime(teraz + 10000);   // 10 s minelo, ale zaden timer nie tyknal
    await page.clock.runFor(1000);
    const c = await txt(page, '#czas'); await ctx.close();
    // Wyswietlacz zaokragla w gore, a ostatnie tykniecie moze wypasc tuz przed pelna sekunda,
    // wiec poprawne sa 00:49 i 00:50. Minutnik liczacy tykniecia pokazalby 00:59.
    wynik(4, c === '00:49' || c === '00:50', `po 10 s bez tykniec + 1 s -> ${c} (oczekiwane 00:49 lub 00:50; liczenie tykniec dalo 00:59)`);
  }

  { // 5. przyciski tylko gdy maja sens; dwa razy Start nie przyspiesza
    const { ctx, page } = await nowaStrona(browser);
    const pauzaNaStarcie = await page.isDisabled('#pauza');
    await wpisz(page, '1');
    await page.click('#start');
    const startWTrakcie = await page.isDisabled('#start');
    await page.evaluate(() => document.getElementById('start').click()); // drugie klikniecie mimo blokady
    await page.clock.runFor(2000);
    const c = await txt(page, '#czas'); await ctx.close();
    wynik(5, pauzaNaStarcie && startWTrakcie && c === '00:58',
      `Pauza wylaczona na starcie: ${pauzaNaStarcie}, Start wylaczony w trakcie: ${startWTrakcie}, po 2xStart i 2 s -> ${c} (oczekiwane 00:58)`);
  }

  { // 6. dlugosci nie da sie zmienic w trakcie cyklu
    const { ctx, page } = await nowaStrona(browser);
    await wpisz(page, '1'); await page.click('#start');
    const wTrakcie = await page.isDisabled('#dlugosc');
    await page.click('#pauza');
    const naPauzie = await page.isDisabled('#dlugosc');
    await page.click('#reset');
    const poResecie = await page.isDisabled('#dlugosc');
    await ctx.close();
    wynik(6, wTrakcie && naPauzie && !poResecie, `pole zablokowane w trakcie: ${wTrakcie}, na pauzie: ${naPauzie}, po resecie odblokowane: ${!poResecie}`);
  }

  { // 7. koniec: zatrzymanie na 00:00, komunikat, dzwiek
    const { ctx, page } = await nowaStrona(browser);
    await page.evaluate(() => { window.__dzwiek = 0; const O = window.AudioContext; if (O) { window.AudioContext = function () { window.__dzwiek++; return new O(); }; } });
    await wpisz(page, '0,05'); await page.click('#start'); await page.clock.runFor(6000);
    const c = await txt(page, '#czas'); const k = await txt(page, '#komunikat');
    const dzwiek = await page.evaluate(() => window.__dzwiek); const tytul = await page.title();
    const startWolny = !(await page.isDisabled('#start'));
    await ctx.close();
    wynik(7, c === '00:00' && k === 'Koniec cyklu!' && dzwiek > 0 && tytul.includes('Koniec') && startWolny,
      `po 3 s cyklu i 6 s czekania -> ${c}, komunikat "${k}", dzwiek: ${dzwiek > 0}, tytul "${tytul}", Start znow dostepny: ${startWolny}`);
  }

  await browser.close();
})();
