// Authentication & User Management
let currentUser = null;
const apiBaseUrl = "http://localhost:5244";

// Check if user is already logged in
function initializeApp() {
  const storedUser = localStorage.getItem('currentUser');
  if (storedUser) {
    currentUser = JSON.parse(storedUser);
    showMainApp();
    applyUserRole();
    renderInventory();
  } else {
    showLoginPage();
  }
}

function showLoginPage() {
  document.getElementById('loginPage').classList.remove('hidden');
  document.getElementById('mainApp').classList.add('hidden');
}

function showMainApp() {
  document.getElementById('loginPage').classList.add('hidden');
  document.getElementById('mainApp').classList.remove('hidden');
  updateTopbarWithUser();
}

function updateTopbarWithUser() {
  const topbar = document.querySelector('.topbar h1');
  if (topbar && currentUser) {
    topbar.textContent = `Welcome, ${currentUser.fullName}!`;
  }
}

async function handleLogin(event) {
  event.preventDefault();
  
  const username = document.getElementById('loginUsername').value;
  const password = document.getElementById('loginPassword').value;
  
  try {
    const response = await fetch(`${apiBaseUrl}/api/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ username, password })
    });

    const data = await response.json();
    
    if (data.success && data.user) {
      currentUser = data.user;
      localStorage.setItem('currentUser', JSON.stringify(currentUser));
      document.getElementById('loginForm').reset();
      showMainApp();
      applyUserRole();
      renderInventory();
    } else {
      alert('Login failed: ' + (data.message || 'Invalid credentials'));
    }
  } catch (error) {
    alert('Error connecting to server. Make sure backend is running on ' + apiBaseUrl);
    console.error(error);
  }
}

function handleLogout() {
  if (confirm('Are you sure you want to log out?')) {
    localStorage.removeItem('currentUser');
    currentUser = null;
    showLoginPage();
  }
}

// User role management
const currentUserRole = () => currentUser?.role || "employee";

function applyUserRole() {
  if (currentUserRole() === "employee") {
    document.querySelectorAll(".manager-only").forEach(element => {
      element.classList.add("hidden");
    });
  } else {
    document.querySelectorAll(".manager-only").forEach(element => {
      element.classList.remove("hidden");
    });
  }
}

/* Write manager for all access, employee for stock-in and stock-out only */

let inventory = [];
let stockHistory = [];
let stockMovements = [];
let expenses = [];
let stockRequests = [];

let editingItemId = null;
let currentStockAction = "";

/* Dom elements */

const inventoryTableBody =
  document.getElementById("inventoryTableBody");

const totalItems =
  document.getElementById("totalItems");

const lowStockCount =
  document.getElementById("lowStockCount");

const inventoryValue =
  document.getElementById("inventoryValue");

const itemModal =
  document.getElementById("itemModal");

const stockModal =
  document.getElementById("stockModal");

const expenseModal =
  document.getElementById("expenseModal");

const itemForm =
  document.getElementById("itemForm");

const stockForm =
  document.getElementById("stockForm");

const expenseForm =
  document.getElementById("expenseForm");

const stockItemSelect =
  document.getElementById("stockItemSelect");

const expenseItemSelect =
  document.getElementById("expenseItemSelect");

const searchInput =
  document.getElementById("searchInput");

const modalTitle =
  document.getElementById("modalTitle");

const addExpenseBtn =
  document.getElementById("addExpenseBtn");

const expenseAmount =
  document.getElementById("expenseAmount");

const expenseSupplier =
  document.getElementById("expenseSupplier");

const expenseDateTime =
  document.getElementById("expenseDateTime");

/* Stock movement / expense helpers */

function recordStockMovement(item, quantity, action) {
  const movement = {
    itemId: item.id,
    itemName: item.name,
    action,
    quantity,
    timestamp: new Date().toISOString(),
    note: action === "stock-in" ? "Stock received" : "Stock issued"
  };

  stockMovements.push(movement);
  stockHistory.push(
    `${formatDateTime(movement.timestamp)} - ${movement.action.toUpperCase()}: ${movement.itemName} (${movement.quantity})`
  );

  return movement;
}

function recordExpense(item, amount, supplier, timestamp) {
  const expense = {
    itemId: item.id,
    itemName: item.name,
    amount,
    supplier,
    timestamp,
    description: `Expense for ${item.name}`
  };

  expenses.push(expense);
  return expense;
}

function generateStockMovementReport(startDate, endDate) {
  const filtered = stockMovements.filter(movement => {
    const time = new Date(movement.timestamp).getTime();
    return time >= startDate.getTime() && time <= endDate.getTime();
  });

  if (filtered.length === 0) {
    return "No stock movements found for the selected period.";
  }

  const lines = filtered.map(movement =>
    `${formatDateTime(movement.timestamp)} - ${movement.action.toUpperCase()} - ${movement.itemName} - ${movement.quantity}`
  );

  return [
    `Stock movement report from ${formatDateTime(startDate.toISOString())} to ${formatDateTime(endDate.toISOString())}:`,
    "",
    ...lines
  ].join("\n");
}

function generateExpenseReport(startDate, endDate) {
  const filtered = expenses.filter(expense => {
    const time = new Date(expense.timestamp).getTime();
    return time >= startDate.getTime() && time <= endDate.getTime();
  });

  if (filtered.length === 0) {
    return "No expenses found for the selected period.";
  }

  const lines = filtered.map(expense =>
    `${formatDateTime(expense.timestamp)} - ${expense.itemName} - ₱${expense.amount.toFixed(2)} - ${expense.supplier}`
  );

  const total = filtered.reduce((sum, expense) => sum + expense.amount, 0);

  return [
    `Expense report from ${formatDateTime(startDate.toISOString())} to ${formatDateTime(endDate.toISOString())}:`,
    "",
    ...lines,
    "",
    `Total expenses: ₱${total.toFixed(2)}`
  ].join("\n");
}

function formatDateTime(value) {
  return new Date(value).toLocaleString("en-PH", {
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
    hour: "2-digit",
    minute: "2-digit"
  });
}

function promptDateRange(message) {
  const start = prompt(`${message}\nEnter start date/time (YYYY-MM-DDTHH:MM)`);
  const end = prompt(`${message}\nEnter end date/time (YYYY-MM-DDTHH:MM)`);

  if (!start || !end) {
    return null;
  }

  const startDate = new Date(start);
  const endDate = new Date(end);

  if (Number.isNaN(startDate.getTime()) || Number.isNaN(endDate.getTime())) {
    alert("Invalid date/time format. Use YYYY-MM-DDTHH:MM.");
    return null;
  }

  return { startDate, endDate };
}

/* Report download */

document.getElementById("reportsBtn")?.addEventListener("click", () => {
  downloadInventoryReport();
});

async function downloadInventoryReport() {
  try {
    const response = await fetch(`${apiBaseUrl}/api/report/inventory`, {
      method: "GET"
    });

    if (!response.ok) {
      alert("Failed to generate report: " + response.statusText);
      return;
    }

    const blob = await response.blob();
    const url = URL.createObjectURL(blob);
    const link = document.createElement("a");
    link.href = url;
    link.download = "inventory-report.pdf";
    document.body.appendChild(link);
    link.click();
    link.remove();
    URL.revokeObjectURL(url);
  } catch (error) {
    alert("Error generating report. See console for details.");
    console.error(error);
  }
}

function buildReportQuery(startDate, endDate) {
  const params = new URLSearchParams();
  params.append("startDate", startDate.toISOString());
  params.append("endDate", endDate.toISOString());
  return params.toString();
}

async function downloadStockMovementReport(startDate, endDate) {
  try {
    const response = await fetch(`${apiBaseUrl}/api/report/stock-movements?${buildReportQuery(startDate, endDate)}`, {
      method: "GET"
    });

    if (!response.ok) {
      alert("Failed to generate stock movement report: " + response.statusText);
      return;
    }

    const blob = await response.blob();
    const url = URL.createObjectURL(blob);
    const link = document.createElement("a");
    link.href = url;
    link.download = "stock-movement-report.pdf";
    document.body.appendChild(link);
    link.click();
    link.remove();
    URL.revokeObjectURL(url);
  } catch (error) {
    alert("Error generating stock movement report. See console for details.");
    console.error(error);
  }
}

async function downloadExpenseReport(startDate, endDate) {
  try {
    const response = await fetch(`${apiBaseUrl}/api/report/expenses?${buildReportQuery(startDate, endDate)}`, {
      method: "GET"
    });

    if (!response.ok) {
      alert("Failed to generate expense report: " + response.statusText);
      return;
    }

    const blob = await response.blob();
    const url = URL.createObjectURL(blob);
    const link = document.createElement("a");
    link.href = url;
    link.download = "expense-report.pdf";
    document.body.appendChild(link);
    link.click();
    link.remove();
    URL.revokeObjectURL(url);
  } catch (error) {
    alert("Error generating expense report. See console for details.");
    console.error(error);
  }
}

/* Inventory Value */

function calculateInventoryValue(){

  let total = 0;

  inventory.forEach(item => {

    item.batches.forEach(batch => {

      total += batch.quantity * item.price;

    });

  });

  return total;

}

/* Format Price */

function formatPrice(value){

  return value.toLocaleString(
    "en-PH",
    {
      minimumFractionDigits: 2,
      maximumFractionDigits: 2
    }
  );

}

/* Total Quantity */

function getTotalQuantity(item){

  return item.batches.reduce((sum, batch) => {

    return sum + batch.quantity;

  }, 0);

}

/* UTD Status */

function getUTDStatus(item){

  const totalQuantity =
    getTotalQuantity(item);

  if(totalQuantity <= 5){

    return {
      text: "Running Out",
      className: "running-out"
    };

  }

  return {
    text: "Safe",
    className: "safe"
  };

}

/* Add Item Modal */

document
  .getElementById("addItemBtn")
  .addEventListener("click", () => {

    editingItemId = null;

    modalTitle.textContent =
      "Add Inventory Item";

    itemForm.reset();

    itemModal.classList.remove("hidden");

  });

/* Close Item Modal */

document
  .getElementById("closeModal")
  .addEventListener("click", () => {

    itemModal.classList.add("hidden");

  });

/* Save Item */

itemForm.addEventListener("submit", (e) => {

  e.preventDefault();

  const name =
    document.getElementById("itemName")
      .value.trim();

  const quantity = parseInt(
    document.getElementById("itemQuantity")
      .value
  );

  const category =
    document.getElementById("itemCategory")
      .value.trim();

  const price = parseFloat(
    document.getElementById("itemPrice")
      .value
  );

  const utd =
    document.getElementById("itemUTD")
      .value;

  if(
    !name ||
    !category ||
    quantity < 0 ||
    price < 0
  ){

    alert("Please enter valid information.");

    return;

  }

  if(editingItemId === null){

    const item = {
      id: Date.now(),
      name,
      category,
      price,
      expanded: false,
      batches: [
        {
          batchId: Date.now(),
          quantity,
          utd
        }
      ]
    };

    inventory.push(item);
    recordStockMovement(item, quantity, "stock-in");

  }

  else{

    const item =
      inventory.find(
        item => item.id === editingItemId
      );

    item.name = name;
    item.category = category;
    item.price = price;

    item.batches[0].quantity = quantity;
    item.batches[0].utd = utd;

  }

  renderInventory();

  itemModal.classList.add("hidden");

});

/* Render Inventory */

function renderInventory(filteredItems = inventory){

  inventoryTableBody.innerHTML = "";

  if(filteredItems.length === 0){

    inventoryTableBody.innerHTML = `
      <tr>
        <td colspan="7">
          No inventory items found.
        </td>
      </tr>
    `;

    updateDashboard();

    return;

  }

  filteredItems.forEach(item => {

    const totalQuantity =
      getTotalQuantity(item);

    const status =
      getUTDStatus(item);

    const row =
      document.createElement("tr");

    row.innerHTML = `

      <td>

        <span
          class="expand-btn"
          onclick="toggleExpand(${item.id})"
        >

          ${item.expanded ? "▲" : "▼"}

        </span>

      </td>

      <td>${item.name}</td>

      <td>₱${formatPrice(item.price)}</td>

      <td>${totalQuantity}</td>

      <td>${item.category}</td>

      <td>

        <span class="${status.className}">
          ${status.text}
        </span>

      </td>

      <td>

        ${currentUserRole() === "manager" ? `

          <button
            class="action-btn"
            onclick="editItem(${item.id})"
          >
            Edit
          </button>

          <button
            class="action-btn delete-btn"
            onclick="deleteItem(${item.id})"
          >
            Delete
          </button>

        ` : ""}

      </td>

    `;

    inventoryTableBody.appendChild(row);

    /* Batch Rows */

    if(item.expanded){

      const batchRow =
        document.createElement("tr");

      batchRow.classList.add("batch-row");

      batchRow.innerHTML = `

        <td colspan="7">

          <div class="batch-container">

            <table class="batch-table">

              <thead>

                <tr>

                  <th>Batch Quantity</th>
                  <th>Use-Thru-Date</th>

                </tr>

              </thead>

              <tbody>

                ${item.batches.map(batch => `

                  <tr>

                    <td>${batch.quantity}</td>

                    <td>${batch.utd}</td>

                  </tr>

                `).join("")}

              </tbody>

            </table>

          </div>

        </td>

      `;

      inventoryTableBody.appendChild(batchRow);

    }

  });

  updateDashboard();

  populateStockDropdown();

}

/* Toggle Expand */

function toggleExpand(id){

  const item =
    inventory.find(
      item => item.id === id
    );

  item.expanded = !item.expanded;

  renderInventory();

}

/* Dashboard */

function updateDashboard(){

  totalItems.textContent =
    inventory.length;

  lowStockCount.textContent =
    inventory.filter(item =>
      getTotalQuantity(item) <= 5
    ).length;

  inventoryValue.textContent =
    `₱${formatPrice(
      calculateInventoryValue()
    )}`;

}

/* Edit Item */

function editItem(id){

  editingItemId = id;

  const item =
    inventory.find(
      item => item.id === id
    );

  modalTitle.textContent =
    "Edit Inventory Item";

  document.getElementById("itemName")
    .value = item.name;

  document.getElementById("itemQuantity")
    .value = item.batches[0].quantity;

  document.getElementById("itemCategory")
    .value = item.category;

  document.getElementById("itemPrice")
    .value = item.price;

  document.getElementById("itemUTD")
    .value = item.batches[0].utd;

  itemModal.classList.remove("hidden");

}

/* Delete Item */

function deleteItem(id){

  const confirmed =
    confirm("Delete this item?");

  if(!confirmed) return;

  const deletedItem =
    inventory.find(
      item => item.id === id
    );

  inventory =
    inventory.filter(
      item => item.id !== id
    );

  stockHistory.push(
    `Deleted item: ${deletedItem.name}`
  );

  renderInventory();

}

/* Search */

searchInput.addEventListener("keyup", () => {

  const keyword =
    searchInput.value.toLowerCase();

  const filteredItems =
    inventory.filter(item => {

      return (
        item.name.toLowerCase().includes(keyword) ||
        item.category.toLowerCase().includes(keyword)
      );

    });

  renderInventory(filteredItems);

});

/* Stock Dropdown */

function populateStockDropdown(){

  stockItemSelect.innerHTML = "";
  expenseItemSelect.innerHTML = "";

  inventory.forEach(item => {

    const totalQuantity =
      getTotalQuantity(item);

    if(
      currentStockAction === "stock-out" &&
      totalQuantity <= 0
    ){
      return;
    }

    const option =
      document.createElement("option");

    option.value = item.id;

    option.textContent =
      `${item.name} (${totalQuantity})`;

    stockItemSelect.appendChild(option);

  });

  inventory.forEach(item => {
    const option = document.createElement("option");
    option.value = item.id;
    option.textContent = item.name;
    expenseItemSelect.appendChild(option);
  });

}

/* Stock In */

document
  .getElementById("stockInBtn")
  .addEventListener("click", () => {

    currentStockAction = "stock-in";

    document.getElementById("stockModalTitle")
      .textContent = "Stock-In";

    document.getElementById("stockUTDLabel")
      .style.display = "block";

    document.getElementById("stockUTD")
      .style.display = "block";

    stockForm.reset();

    stockModal.classList.remove("hidden");

  });

/* Stock Out */

document
  .getElementById("stockOutBtn")
  .addEventListener("click", () => {

    currentStockAction = "stock-out";

    document.getElementById("stockModalTitle")
      .textContent = "Stock-Out";

    document.getElementById("stockUTDLabel")
      .style.display = "none";

    document.getElementById("stockUTD")
      .style.display = "none";

    stockForm.reset();

    stockModal.classList.remove("hidden");

  });

/* Close Stock Modal */

document
  .getElementById("closeStockModal")
  .addEventListener("click", () => {

    stockModal.classList.add("hidden");

  });

/* Add Expense */

addExpenseBtn?.addEventListener("click", () => {
  expenseForm.reset();
  expenseDateTime.value = new Date().toISOString().slice(0, 16);
  expenseModal.classList.remove("hidden");
});

/* Close Expense Modal */

document
  .getElementById("closeExpenseModal")
  .addEventListener("click", () => {

    expenseModal.classList.add("hidden");

  });

/* Expense Transaction */

expenseForm.addEventListener("submit", (e) => {
  e.preventDefault();

  const itemId = Number(expenseItemSelect.value);
  const amount = parseFloat(expenseAmount.value);
  const supplier = expenseSupplier.value.trim();
  const timestamp = expenseDateTime.value;

  if (!itemId || isNaN(amount) || amount <= 0 || !supplier || !timestamp) {
    alert("Enter valid expense details.");
    return;
  }

  const item = inventory.find(item => item.id === itemId);

  if (!item) {
    alert("Selected item no longer exists.");
    return;
  }

  recordExpense(item, amount, supplier, timestamp);
  stockHistory.push(
    `${formatDateTime(timestamp)} - Expense: ${item.name} ₱${amount.toFixed(2)} via ${supplier}`
  );

  expenseModal.classList.add("hidden");
  alert("Expense recorded.");
});

/* Stock Transaction */

stockForm.addEventListener("submit", (e) => {

  e.preventDefault();

  const itemId =
    Number(stockItemSelect.value);

  const quantity =
    parseInt(
      document.getElementById("stockQuantity")
        .value
    );

  const utd =
    document.getElementById("stockUTD")
      .value;

  if(quantity <= 0 || isNaN(quantity)){

    alert("Enter valid quantity.");

    return;

  }

  const item =
    inventory.find(
      item => item.id === itemId
    );

  /* STOCK-IN */

  if(currentStockAction === "stock-in"){

    item.batches.push({

      batchId: Date.now(),
      quantity,
      utd

    });

    item.batches.sort((a, b) => {

      return new Date(a.utd) - new Date(b.utd);

    });

    recordStockMovement(item, quantity, "stock-in");

  }

  /* STOCK-OUT */

  else{

    let remaining = quantity;

    item.batches.sort((a, b) => {

      return new Date(a.utd) - new Date(b.utd);

    });

    for(let batch of item.batches){

      if(remaining <= 0) break;

      if(batch.quantity >= remaining){

        batch.quantity -= remaining;

        remaining = 0;

      }

      else{

        remaining -= batch.quantity;

        batch.quantity = 0;

      }

    }

    item.batches =
      item.batches.filter(
        batch => batch.quantity > 0
      );

    recordStockMovement(item, quantity, "stock-out");

  }

  renderInventory();

  stockModal.classList.add("hidden");

});

/* Reports */

document
  .getElementById("financialBtn")
  .addEventListener("click", () => {

    const range = promptDateRange("Generate expense report");
    if (!range) return;

    downloadExpenseReport(range.startDate, range.endDate);

  });

document
  .getElementById("stockHistoryBtn")
  .addEventListener("click", () => {

    const range = promptDateRange("Generate stock movement report");
    if (!range) return;

    downloadStockMovementReport(range.startDate, range.endDate);

  });

/* Log out */

document
  .getElementById("logoutBtn")
  .addEventListener("click", () => {
    handleLogout();
  });

/* Login Form Handler */
document.getElementById("loginForm")?.addEventListener("submit", handleLogin);

/* Initialize */
initializeApp();