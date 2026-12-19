# Implementation Plan: Kërkim dhe filtrim

- Ruhet metoda ekzistuese `ExpensesController.Index`.
- Fusha kërkimi: `Expense.Description`.
- Filtri: `Expense.Category`.
- Renditja: `Date` dhe `Id`.
- Query param: `searchTerm`, `selectedCategory`, `sortOrder`.
- Security: index mbetet publik, pronarët nuk zbulohen.
