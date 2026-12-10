# Minutnik

Minutnik w jednym pliku `index.html` (HTML + JavaScript, bez bibliotek). Uruchomienie: otwórz `index.html` w przeglądarce.

## Siedem zasad

Listy zasad z lekcji nie miałem, więc agent przyjął siedem zasad na podstawie treści zadania. **Porównaj je z lekcją przed oddaniem.**

| Nr | Zasada | Commit | Podejścia |
| -- | ------ | ------ | --------- |
| 1 | Długość można wpisać z przecinkiem albo z kropką (`25,5` = `25.5` = 25 min 30 s) | `prosba 1` | 1 |
| 2 | Zła długość (puste pole, 0, liczba ujemna, tekst, więcej niż 180 min) nie uruchamia minutnika, tylko pokazuje komunikat | `prosba 2` | 1 |
| 3 | Czas jest zawsze pokazany jako MM:SS, z zerem na początku | `prosba 3` | 1 |
| 4 | Odliczanie liczy się od zegara, a nie od liczby tyknięć, więc minutnik nie spóźnia się, gdy karta jest w tle | `prosba 4` | 1 (patrz niżej) |
| 5 | Przyciski działają tylko wtedy, gdy mają sens; drugi Start nie uruchamia drugiego odliczania | `prosba 5` | 1 |
| 6 | Długości nie da się zmienić w trakcie cyklu, także na pauzie | `prosba 6` | 1 |
| 7 | Na końcu cyklu minutnik staje na 00:00, pokazuje „Koniec cyklu!”, wydaje dźwięk i zmienia tytuł karty | `prosba 7` | 1 |

Wszystkie siedem zasad naraz sprawdza `testy/test-zasady.js` w prawdziwej przeglądarce (Chromium przez Playwright, z przewijanym zegarem). Ostatni wynik to siedem razy OK.

Po dodaniu zasady 5 test zasady 4 raz pokazał 00:50 zamiast 00:49. Błąd był w teście, nie w minutniku. Wyświetlacz zaokrągla w górę, a ostatnie tyknięcie mogło wypaść tuż przed pełną sekundą. Poprawiony test zatrzymuje zegar strony i przyjmuje 00:49 albo 00:50. Wersja liczona tyknięciami pokazywała w tym teście 00:59.

## Własną ręką: lista

**Do zrobienia przez ucznia.** W `index.html` są dwa komentarze `WŁASNĄ RĘKĄ: lista`: jeden w HTML, w miejscu, gdzie ma stać lista, i jeden w JavaScript, w miejscu, gdzie kończy się cykl. Historię skończonych cykli wpisujesz sam i zapisujesz osobnym commitem:

```
git commit -am "wlasna reka: historia cykli"
```

## Czytanie zmian agenta

Każda zmiana agenta to osobny commit. Uczeń zaznacza tu, które przeczytał.

| Commit | Przeczytane |
| ------ | ----------- |
| punkt wyjścia | ☐ |
| prośba 1 | ☐ |
| prośba 2 | ☐ |
| prośba 3 | ☐ |
| prośba 4 | ☐ |
| prośba 5 | ☐ |
| prośba 6 | ☐ |
| prośba 7 | ☐ |

## Cztery liczby (stan na 10.12.2026)

**1–2. Na ile tokenów rozpada się pierwsza wiadomość do agenta.** Mierzyłem treść zadania „Minutnik, który spełnia siedem zasad naraz” wklejoną do agenta oraz jej tłumaczenie na angielski. Oba teksty są w `testy/wiadomosc-pl.txt` i `testy/wiadomosc-en.txt`.

| Narzędzie | Po polsku | Po angielsku |
| --------- | --------- | ------------ |
| Tokenizer mojego modelu (Claude) | **brak liczby** | **brak liczby** |
| `gpt-tokenizer` 2.9.0, kodowanie `o200k_base` (tokenizer OpenAI) | 358 | 288 |
| `@anthropic-ai/tokenizer` 0.0.4 (stary tokenizer Claude, sprzed Claude 3) | 530 | 299 |

Dlaczego brakuje liczby: tokenizer obecnych modeli Claude nie jest publicznie dostępny. Dokładny wynik daje tylko zapytanie `count_tokens` do API Anthropic, a ta sesja nie miała klucza API. Dwa pozostałe narzędzia liczą inaczej niż model, ale pokazują to samo zjawisko. Polski tekst ma o 9% mniej znaków (1151 wobec 1263), a rozpada się na więcej tokenów: 1,2 raza więcej w `o200k_base` i 1,8 raza więcej w starym tokenizerze Claude.

**3. Okno kontekstu: 1 000 000 tokenów (1M).**
**4. Maksymalna długość odpowiedzi: 128 000 tokenów (128K)** w zwykłym, synchronicznym API.

Źródło obu wartości: [Models overview, dokumentacja Anthropic](https://platform.claude.com/docs/en/models/overview), tabela „Latest models”, wiersze „Context window” i „Max output”, odczyt 10.12.2026. Wszystkie cztery najnowsze modele z tej tabeli mają te same wartości. Nazwę swojego modelu sprawdzisz w Claude Code poleceniem `/model`.

## Próba: `25,5` i `25.5` w polu długości

Wpisywane z klawiatury w Chromium, w ustawieniach przeglądarki polskich (`pl-PL`) i angielskich (`en-US`). Potem kliknięcie Start i odczyt ekranu po 3 sekundach. Skrypt: `testy/test-przecinek.js`.

**Wersja startowa** (commit „punkt wyjścia”, pole `type="number"`):

| Wpis | Co zostało w polu | Ekran po 3 s | Co się stało |
| ---- | ----------------- | ------------ | ------------ |
| `25,5` | `255` | `254:57` | Przecinek zniknął po cichu i minutnik odliczał **255 minut**, bez żadnego ostrzeżenia. Tak samo w `pl-PL` i `en-US`. |
| `25.5` | `25.5` | `25:27` | Dobrze: 25 min 30 s minus 3 s. |

**Wersja końcowa** (po zasadach 1–7):

| Wpis | Co zostało w polu | Ekran po 3 s | Co się stało |
| ---- | ----------------- | ------------ | ------------ |
| `25,5` | `25,5` | `25:27` | Dobrze: 25 min 30 s. Przecinek jest czytany jak kropka. |
| `25.5` | `25.5` | `25:27` | Dobrze, tak samo jak przecinek. |

## Testy

Potrzebny jest Node.js i Playwright z Chromium.

```
node testy/test-zasady.js "$(pwd)/index.html"
node testy/test-przecinek.js "$(pwd)/index.html"
```
