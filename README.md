# PocketGoods (Windows - WPF/C#)

PocketGoods is a Windows application built with **C#** and **WPF**, designed as the native Windows version of PocketGoods.  
The project follows a modular architecture with **Core**, **CoreUI**, **ProductFeature**, **AuthenticationFeature**, **WishlistFeature** and **SettingsFeature** modules, focusing on scalability, maintainability, and modern best practices.

---

## 🚀 Tech Stack
- **Language:** C#  
- **UI Framework:** WPF/MaterialDesignInXamlToolkit
- **Dependency Injection:** Microsoft.Extensions.DependencyInjection
- **Networking:** System.Net.Http  
- **State Management:** CommunityToolkit.Mvvm  
- **Testing:**  
  - **Integration Tests:** Xunit/FluentAssertions
  - **End-to-End Tests:** Appium.WebDriver/Xunit/FluentAssertions

---

## 🛠️ Features
- 📱 Fully responsive
- 🔐 Authentication & authorization 
- 🛍️ Product listing & details
- ❤️ Wishlist management
- ⚙️ Application settings
- ⚡ Modern + Modular Clean architecture  

---

## 📂 Project Structure
```
pocketgoods_WPF/
├── Main/ # Main app module
├── Core/ # Core logic
├── Core.Tests/ # Core module tests
├── CoreUI.PreviewHost/ # CoreUI UI Preview Module
├── CoreUI/ # Reusable UI components
├── Features.PreviewHost/ # Features UI Preview Module
├── Features.Tests/ # Features module tests
├── ProductFeature/ # Product listing and details
├── AuthenticationFeature/ # Login / Signup
├── WishlistFeature/ # Wishlist management
├── SettingsFeature/ # application settings management
├── PocketGoodsEnd2EndTests/ # End to end tests
└── README.md
```

---

## 🤝 Contributing
Contributions are welcome! Please open an issue or submit a pull request.
