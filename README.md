# Minutnik

Otwórz `index.html` w przeglądarce. Siedem zasad to commity „prosba 1” – „prosba 7”.

## Cztery liczby (10.12.2026)

Pierwsza wiadomość do agenta: treść zadania „Minutnik, który spełnia siedem zasad naraz” i jej tłumaczenie na angielski.

| Narzędzie | Po polsku | Po angielsku |
| --------- | --------- | ------------ |
| tokenizer modelu Claude | brak liczby* | brak liczby* |
| `gpt-tokenizer` 2.9.0 (`o200k_base`) | 358 | 288 |
| `@anthropic-ai/tokenizer` 0.0.4 | 530 | 299 |

\* Tokenizer obecnych modeli Claude nie jest publiczny. Dokładną liczbę daje tylko API (`count_tokens`), a sesja nie miała klucza API.

- Okno kontekstu: **1M tokenów**, źródło: [Models overview](https://platform.claude.com/docs/en/models/overview), odczyt 10.12.2026
- Maksymalna długość odpowiedzi: **128K tokenów**, źródło: [Models overview](https://platform.claude.com/docs/en/models/overview), odczyt 10.12.2026

## Próba `25,5` i `25.5`

| Wersja | `25,5` | `25.5` |
| ------ | ------ | ------ |
| startowa (pole `type="number"`) | przecinek znika, w polu zostaje `255`, minutnik odlicza 255 minut | 25:30, dobrze |
| końcowa | 25:30, dobrze | 25:30, dobrze |
