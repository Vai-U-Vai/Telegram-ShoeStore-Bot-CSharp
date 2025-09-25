# WPF Telegram Bot Manager for a Shoe Store

## About The Project

This project features a desktop management application, built with WPF, that controls a Telegram bot for an online shoe store. The bot interacts with users in Telegram, processes commands to display a product catalog, and manages the conversation state.

Developed as a C# course assignment, this project showcases skills in creating multi-threaded applications, working with external APIs, database integration using Entity Framework Core, and UI development on the .NET 8 platform.

The core of the project is the bot's backend logic, while the WPF application serves as a control panel to launch and manage the bot.

## ⚙️ Features

*   **Product Catalog Browsing:** Users can view the product catalog via commands in Telegram.
*   **Filtered Search:** The bot supports filtering shoes by gender, name, and season, demonstrating complex query logic.
*   **Interactive Conversation:** The bot guides the user through the catalog using interactive menus and commands.

## 🛠️ Tech Stack

*   **Language:** C#
*   **Platform:** **.NET 8**
*   **Backend Logic:**
    *   **External API Integration:** `Telegram.Bot` library for communication with the Telegram Bot API.
    *   **Database:** **Entity Framework Core** for data access.
    *   **DBMS:** **MS SQL Server**.
*   **Control Panel UI:** WPF (Windows Presentation Foundation) for the desktop management application.
*   **Concurrency:** The application is designed to handle bot operations in a separate thread to keep the UI responsive.

## 🔐 How to Run

The code in this repository is for educational purposes. To run the project, you will need to:

1.  **Set up the Database:**
    *   Create an MS SQL Server database.
    *   Update the connection string in the `ApplicationContext` class to point to your database.
    *   (Optional: Add instructions on running EF migrations if you have them).

2.  **Configure the Telegram Bot:**
    *   Create a new bot in Telegram by talking to `@BotFather` to get an API token.
    *   Insert your token into the `ApiClient` class.

3.  **Launch the Application:**
    *   Build and run the WPF application. This will start the bot.

---

<details>
<summary>🇷🇺 Русская версия</summary>

### О проекте

Этот проект — десктопное приложение на WPF, которое запускает и управляет Telegram-ботом для демонстрации каталога товаров. Бот взаимодействует с пользователем через команды в Telegram, обрабатывает запросы и управляет состоянием диалога.

Проект был разработан в рамках курса по C# и демонстрирует навыки создания многопоточных приложений, работы с внешними API, базами данных и разработки UI на платформе .NET.

### ⚙️ Функционал

*   Просмотр каталога товаров через команды в Telegram.
*   Фильтрация поиска обуви по полу, названию обуви, сезону.

### 🛠️ Стек технологий

*   **Язык:** C#
*   **Платформа:** .NET 8
*   **UI (управляющее приложение):** WPF (Windows Presentation Foundation)
*   **Взаимодействие с Telegram:** Telegram.Bot
*   **База данных:** Entity Framework Core
*   **СУБД:** MS SQL Server

### 🔐 Исходный код

Код в этом репозитории является учебным. Для запуска потребуется:

1.  Создать базу данных MS SQL Server и прописать строку подключения в коде (в классе `ApplicationContext`).
2.  Получить API-токен у `@BotFather` в Telegram и вставить его в коде (в классе `ApiClient`).
3.  Запустить WPF-приложение.

</details>
