# Introduction to SQL

**1. What is SQL?**
SQL (Structured Query Language) is the standard language used to communicate with Relational Database Management Systems (RDBMS). It is essential for full-stack development and data engineering, allowing you to seamlessly connect backend logic with persistent data storage.

**2. Core Definitions:**
* **Database:** An organized collection of structured data.
* **Table:** A structured set of data held in a database, consisting of columns (attributes) and rows (records).
* **Query:** A precise request for data from a database.

**3. The Fundamental Commands (CRUD):**
SQL primarily revolves around four core operations: Create, Read, Update, and Delete.

* **SELECT (Read):** Retrieves data from a database.
  *Example:* `SELECT first_name, last_name FROM employees;` 
  *(Retrieves only the first and last names of all employees)*

* **INSERT (Create):** Adds new records to a table.
  *Example:* `INSERT INTO employees (first_name, age) VALUES ('Sara', 28);`

* **UPDATE (Update):** Modifies existing records.
  *Example:* `UPDATE employees SET age = 29 WHERE first_name = 'Sara';`

* **DELETE (Delete):** Removes records from a table.
  *Example:* `DELETE FROM employees WHERE age < 18;`

**4. Filtering Results:**
Use the `WHERE` clause to extract only those records that fulfill a specified condition.
*Example:* `SELECT * FROM employees WHERE department = 'Engineering';`