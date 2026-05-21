# TaskApp — Lista de Tareas en .NET MAUI
**Actividad de Desarrollo Móvil | UNIBE**

---

## 📋 Descripción

Aplicación móvil desarrollada en **.NET MAUI** (Visual Studio 2022/2026) que permite agregar, editar, eliminar y marcar como completadas tareas personales, con persistencia en una base de datos SQLite local.

---

## 🛠️ Requisitos

| Herramienta | Versión |
|---|---|
| Visual Studio | 2022 v17.8+ o 2026 |
| .NET SDK | 8.0 |
| Workload MAUI | `dotnet workload install maui` |
| Android SDK | API 21+ (Android 5.0) |

---

## 🚀 Cómo ejecutar

### 1. Clonar / abrir el proyecto
```
Archivo → Abrir → Proyecto/Solución → TaskApp.csproj
```

### 2. Instalar dependencias NuGet
Visual Studio las restaura automáticamente.  
O desde la terminal:
```bash
dotnet restore
```

### 3. Seleccionar plataforma destino
En la barra superior de VS selecciona:
- **Android Emulator** (recomendado para pruebas)
- **iOS Simulator** (requiere macOS)
- **Windows Machine**

### 4. Ejecutar
```
F5  →  Iniciar depuración
Ctrl+F5  →  Iniciar sin depuración
```

---

## 📁 Estructura del Proyecto

```
TaskApp/
├── Models/
│   └── TaskItem.cs           ← Entidad de la tarea (SQLite)
├── Services/
│   └── DatabaseService.cs    ← CRUD con SQLite-net
├── ViewModels/
│   ├── BaseViewModel.cs      ← INotifyPropertyChanged
│   ├── RelayCommand.cs       ← ICommand reutilizable
│   ├── MainViewModel.cs      ← Lógica de la pantalla principal
│   └── TaskDetailViewModel.cs← Lógica de agregar/editar
├── Views/
│   ├── MainPage.xaml         ← Lista de tareas (UI)
│   ├── MainPage.xaml.cs
│   ├── TaskDetailPage.xaml   ← Formulario agregar/editar
│   └── TaskDetailPage.xaml.cs
├── Converters/
│   └── Converters.cs         ← BoolToStrikethrough, etc.
├── App.xaml / App.xaml.cs
├── AppShell.xaml             ← Navegación Shell
├── MauiProgram.cs            ← Inyección de dependencias
└── TaskApp.csproj
```

---

## 🏗️ Arquitectura

El proyecto sigue el patrón **MVVM** (Model-View-ViewModel):

```
View (XAML)  ←→  ViewModel (C#)  ←→  Service (DatabaseService)  ←→  SQLite
     ↑                  ↑
 Binding           ICommand / INotifyPropertyChanged
```

---

## ✅ Funcionalidades implementadas

| Requisito | Estado |
|---|---|
| Pantalla principal con lista de tareas | ✅ |
| Botón para agregar nueva tarea | ✅ |
| Pantalla de edición (nombre + descripción) | ✅ |
| Almacenamiento en SQLite | ✅ |
| Eliminar tarea (swipe o confirmación) | ✅ |
| Marcar tarea como completada | ✅ |
| Manejo de errores y excepciones | ✅ |
| Validación de campos obligatorios | ✅ |
| Indicador de carga (ActivityIndicator) | ✅ |
| Pull-to-refresh en la lista | ✅ |

---

## 📦 Paquetes NuGet

| Paquete | Versión | Uso |
|---|---|---|
| `sqlite-net-pcl` | 1.9.172 | ORM para SQLite |
| `SQLitePCLRaw.bundle_green` | 2.1.8 | Driver nativo SQLite |

---

## 🎨 Diseño UI

- Tema oscuro con paleta **Navy + Crimson**
- Swipe-to-delete / swipe-to-edit en cada tarea
- Checkbox inline para completar tareas rápidamente
- FAB (Floating Action Button) para nueva tarea

---

## ⚠️ Manejo de errores

Todos los métodos async están envueltos en bloques `try/catch`:
- Errores de base de datos → `DisplayAlert` con mensaje descriptivo
- Validación de formulario antes de guardar
- `IsBusy` evita doble ejecución de comandos concurrentes
