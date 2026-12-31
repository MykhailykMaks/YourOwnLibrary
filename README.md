# YourOwnLibrary

A personal library for Windows. Add books with covers, narrow the collection by genre and title, and reopen a book from recent history when you forget its name.

**Team coursework** · C# · .NET 8 · WPF · MVVM · Local JSON storage

[My contributions](#my-contributions) · [Try it locally](#try-it-locally) · [Original team repository](https://github.com/Haicchi/2Kyrs-Kyrsach)

## Finding a book twice

Imagine you remember a book's cover and genre, but only one word from its title. Type that word, select a genre and sort by rating. Open a promising book to inspect its details. The next time you want it, go straight to history.

```mermaid
flowchart LR
    A["First visit"] --> B["Filter by genre"]
    B --> C["Search and sort"]
    C --> D["Book details"]
    E["Next visit"] --> F["Recent history"]
    F --> D
```

The [history view model](YourOwnLibrary/ViewModel/HistoryViewModel.cs) keeps up to 20 entries. Opening the same title by the same author moves it to the top, so repeat visits leave room for other books.

## My contributions

I worked on the WPF interface and interaction details. The links below trace my changes through pull requests merged into the team's repository.

| Area | What I contributed |
| --- | --- |
| Visual design | [Initial layouts](https://github.com/Haicchi/2Kyrs-Kyrsach/pull/2) and [design refinements](https://github.com/Haicchi/2Kyrs-Kyrsach/pull/13) |
| Account access | [Registration and sign-in screens](https://github.com/Haicchi/2Kyrs-Kyrsach/pull/8) and [account button](https://github.com/Haicchi/2Kyrs-Kyrsach/pull/17) |
| Everyday use | [Catalogue, account and history windows](https://github.com/Haicchi/2Kyrs-Kyrsach/pull/19) and [a hint for deleting several books](https://github.com/Haicchi/2Kyrs-Kyrsach/pull/24) |

## Try it locally

Use Windows with the .NET 8 SDK. From the root of a fresh checkout, run the named project in Release mode.

```powershell
dotnet run --project .\YourOwnLibrary\YourOwnLibrary.csproj --configuration Release
```

A fresh checkout starts with an empty catalogue. The app keeps profiles, covers and reading history on the computer where it runs. The interface is in Ukrainian. Start as a guest and add a fictional book with a sample cover. Open the detail view, close it and check history. Guest books and history reset when the main window starts again. Use a synthetic local account to try a persistent collection.

## Inside the app

- [Book editor](YourOwnLibrary/ViewModel/BookEditorViewModel.cs) validates the title, author, publisher, year, page count, genre, cover and rating.
- [Catalogue](YourOwnLibrary/ViewModel/BookViewModel.cs) coordinates editing and deletion. [Filters](YourOwnLibrary/ViewModel/BookFilterViewModel.cs) combine title search, selected genres and favourites.
- [Session service](YourOwnLibrary/Services/SessionService.cs) selects separate paths for the catalogue and history. The [file service](YourOwnLibrary/Services/JsonFileService.cs) reads and writes the local JSON files.
