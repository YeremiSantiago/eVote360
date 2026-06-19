# eVote360 - Plataforma de Votación Electrónica

[![.NET](https://img.shields.io/badge/.NET-8.0+-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4)](https://docs.microsoft.com/aspnet/core)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## 📋 Descripción

**eVote360** es una plataforma web de votación electrónica desarrollada en ASP.NET Core que permite gestionar de manera integral todo el ciclo electoral. Desde el registro y validación segura de electores mediante autenticación y OCR de documentos, hasta la configuración y administración de procesos electorales, el despliegue de boletas con candidatos y partidos, y la emisión de votos de forma confidencial.

## ✨ Características Principales

### 🗳️ Para Electores
- **Validación de identidad con OCR**: Subida de cédula y extracción automática de datos mediante Tesseract OCR
- **Proceso de votación seguro**: Verificación de elegibilidad y prevención de votos duplicados
- **Boleta digital interactiva**: Selección de candidatos por puesto electivo
- **Confirmación por email**: Resumen de votación enviado al correo electrónico

### 👨‍💼 Para Administradores
- **Gestión de Puestos Electivos**: Creación, edición y activación/desactivación
- **Mantenimiento de Ciudadanos**: Registro y control de electores
- **Administración de Partidos Políticos**: Gestión completa con logos y siglas
- **Control de Usuarios**: Administración de roles (Administrador y Dirigente Político)
- **Asignación de Dirigentes**: Vinculación de dirigentes con partidos políticos
- **Gestión de Elecciones**: Inicio, seguimiento y finalización de procesos electorales
- **Resumen Electoral**: Visualización de estadísticas por año

### 🎯 Para Dirigentes Políticos
- **Mantenimiento de Candidatos**: Registro y gestión de candidatos del partido
- **Alianzas Políticas**: Sistema de solicitudes y gestión de alianzas entre partidos
- **Asignación de Candidatos**: Vinculación de candidatos a puestos electivos
- **Dashboard del Partido**: Visualización de indicadores y estadísticas

## 🛠️ Stack Tecnológico

### Backend
- **ASP.NET Core 8/9** - Framework web
- **Entity Framework Core** - ORM con enfoque Code First
- **AutoMapper** - Mapeo entre entidades, DTOs y ViewModels

### Arquitectura
- **Arquitectura Onion** - Separación de responsabilidades en capas
- **Repository Pattern** - Repositorios genéricos para acceso a datos
- **Service Layer** - Servicios genéricos para lógica de negocio
- **DTOs** - Transferencia de datos entre capas
- **ViewModels** - Validaciones y presentación

### Frontend
- **Razor Views** - Motor de vistas de ASP.NET Core
- **Bootstrap** - Framework CSS para diseño responsivo

### Seguridad y Validación
- **Tesseract OCR** - Reconocimiento óptico de caracteres para validación de identidad
- **Validaciones en ViewModels** - Validación de datos en servidor y cliente

## 🚀 Instalación y Configuración

### Requisitos Previos
- .NET 8.0 o .NET 9.0 SDK
- SQL Server (o SQL Server Express)
- Tesseract OCR instalado en el sistema
- Visual Studio 2022 o VS Code

### Pasos de Instalación

1. **Clonar el repositorio**
```bash
git clone https://github.com/YeremiSantiago/eVote360.git
cd eVote360








