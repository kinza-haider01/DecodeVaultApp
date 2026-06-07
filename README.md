# DecodeVaultApp - Database Integration Dashboard

A professional, industrial-grade Windows Forms desktop application built using **C#** and the **.NET Framework**. This project showcases a decoupled three-tier architecture that seamlessly bridges a modern graphical user interface with a persistent SQL Server relational database using **ADO.NET** connection-oriented architecture.

---

## 🚀 Key Features

* **Full CRUD Lifecycle:** Seamlessly Create, Read, Update, and Delete customer profiles dynamically.
* **Modern Dashboard UI:** Engineered with minimalist flat design elements, proportional grid structures, and clear tracking components.
* **Interactive Grid Selection Sync:** Integrates safe `DataGridView` cell-click mappings that immediately feed active rows back into input textboxes for zero-friction editing.
* **Bulletproof Architecture:** Implements robust guard clauses (such as active `RowIndex` validation) to shield the runtime execution layer from null-reference application crashes.

---

## 🛠️ Tech Stack & Core Concepts

* **Language & Runtime:** C# (.NET Framework)
* **Database Engine:** Microsoft SQL Server (LocalDB / MSSQLLocalDB)
* **Data Access Layer:** ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataReader`)
* **Software Pattern:** Three-Tier Decoupled Architecture (`UI Layer` $\rightarrow$ `Service Layer` $\rightarrow$ `Data Access Layer`)

---

## 🗄️ Relational Database Schema

The backend operations are anchored on a highly optimized database schema enforcing explicit primary keys and data uniqueness:

```sql
CREATE DATABASE DecodeVaultDB;
GO

USE DecodeVaultDB;
GO

CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1),
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    CONSTRAINT PK_Customers PRIMARY KEY (CustomerID)
);
GO
