# Minutnik (Zadanie 3.1)

Projekt Avalonia: `dotnet build`, potem `dotnet run`. Cała logika jest w `MainWindow.axaml.cs`, a zegar to `DispatcherTimer`.

Siedem zasad z lekcji: praca 25 min i przerwa 5 min (obie do zmiany w oknie), jeden przycisk start/pauza i drugi reset, widoczny licznik skończonych cykli, przerwa startuje sama po pracy, czas jako `mm:ss`, interfejs po polsku i nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Każda prośba do agenta ma swój commit (`prosba 1`, `prosba 2`).

## Cztery liczby (16.12.2026)

Pierwsza wiadomość do agenta to prośba z lekcji („Zbuduj minutnik w tym projekcie Avalonia…”, 462 znaki), a po angielsku jej tłumaczenie (494 znaki).

| Liczba | Wynik | Narzędzie / źródło |
| --- | --- | --- |
| Tokeny – wiadomość po polsku | 155 | `gpt-tokenizer` 2.9.0, kodowanie `o200k_base` |
| | 202 | `@anthropic-ai/tokenizer` 0.0.4 (starszy tokenizer Claude) |
| Tokeny – ta sama wiadomość po angielsku | 113 | `gpt-tokenizer` 2.9.0, `o200k_base` |
| | 115 | `@anthropic-ai/tokenizer` 0.0.4 |
| Tokeny według tokenizera mojego modelu (Claude) | brak liczby | dokładną liczbę podaje tylko płatne API (`count_tokens`), do którego nie miałem klucza |
| Okno kontekstu modelu Claude | 1 000 000 tokenów | [Models overview, Anthropic](https://platform.claude.com/docs/en/models/overview), odczyt 10.12.2026 |
| Maksymalna długość odpowiedzi | 128 000 tokenów | ta sama strona, odczyt 10.12.2026 |

## Próba `25,5` i `25.5`

Wpisane w pole „Praca (min)”, Windows z polskimi ustawieniami (sprawdzone w Avalonii z kulturą `pl-PL`):

| Wersja | `25,5` | `25.5` |
| --- | --- | --- |
| po prośbie 1 | pole pokazało „26”, a minutnik dalej pokazywał i liczył 25:00 | pole wróciło do „25”, minutnik 25:00 |
| po prośbie 2 | pole „25,5”, minutnik 25:30 | pole zmienia się na „25,5”, minutnik 25:30 |
