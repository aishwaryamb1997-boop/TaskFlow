# TaskFlow – WPF Kanban Board

TaskFlow is a professional desktop Kanban board application built using WPF and MVVM.  
It allows users to manage tasks across **To Do**, **In Progress**, and **Done** columns with a clean, responsive UI.

---

## ✨ Features

- Add new tasks
- Move tasks between columns (buttons + drag & drop)
- Inline rename/edit tasks (double-click)
- Persistent storage using JSON
- Auto-load tasks on app startup
- Clean MVVM architecture
- No third-party frameworks or NuGet dependencies

---

## 🛠 Tech Stack

- **C#**
- **WPF (.NET Framework 4.8.1)**
- **MVVM pattern**
- ObservableCollection
- DataTemplates & ResourceDictionaries
- JSON persistence (System.Runtime.Serialization)

---

## 📂 Project Architecture

- **Models** – Task and board state models
- **ViewModels** – UI logic and commands
- **Views** – WPF XAML UI
- **Resources** – Templates and styles
- **Services** – Persistence logic
- **Commands** – Reusable ICommand implementation

---

## ▶️ How to Run

1. Open the solution in **Visual Studio 2022**
2. Ensure target framework is **.NET Framework 4.8.1**
3. Build and run the project
4. Tasks are saved automatically to:
%AppData%\TaskFlow\board.json


---

## 🚀 Future Enhancements

- Delete tasks
- Edit task description
- Autosave on every change
- Keyboard shortcuts (Enter / Esc)
- Task filtering and search

---

## 👩‍💻 Author

**Aishwarya M B**  
Aspiring Software Engineer | WPF & C#  

