# 🩸 Blood Bank Management System

A comprehensive desktop application built with **C# Windows Forms** and **SQL Server** to streamline blood bank operations, manage donors, track inventory, and handle blood requests efficiently.

## 📌 Features

- **Donor Management:** Add, update, delete, and search donors. Auto-calculate age and eligibility.
- **Appointment Management:** Book, view, and cancel appointments for blood donation. Prevents past-date booking.
- **Blood Request Management:** Create new blood requests for patients, auto-fetch hospital details, and prevent duplicate pending requests.
- **Blood Issue (Fulfillment):** Issue blood units to fulfill requests with real-time inventory checking and stock validation.
- **Search Blood Inventory:** Search available blood units by city and blood group using Stored Procedures and Table-Valued Functions.
- **Dashboard / Main Menu:** Easy navigation across all modules.

## 🛠️ Tech Stack

- **Frontend:** C# (.NET Framework), Windows Forms
- **Backend/Database:** Microsoft SQL Server (T-SQL)
- **Database Connectivity:** ADO.NET (`SqlConnection`, `SqlCommand`, Stored Procedures)
- **IDE:** Visual Studio

## 🗄️ Database Schema Overview

The database (`BloodBankDB.sql`) consists of the following core tables:
- `Donor`, `Patient`, `Hospital`, `BloodBank`, `Staff`
- `Donation`, `Blood_Unit`, `Blood_Request`, `Blood_Issue`
- `Appointment`, `City`, `Donation_Camp`

### Key Database Objects Used:
- **Stored Procedures:** `book_appointment`, `cancel_appt`, `make_blood_request`, `issue_blood`, `search_blood`
- **Functions:** `find_blood_in_city`, `check_can_donate`, `total_blood_donated`, `bank_inventory_summary`

## 🚀 How to Run This Project

1. **Clone the repository:**
   ```bash
   git clone https://github.com/YourUsername/BloodBankManagementSystem.git