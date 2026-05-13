// Toggle sidebar collapse
function toggleSidebar() {
  const sidebar = document.getElementById("tmsSidebar");
  sidebar.classList.toggle("collapsed");

  // Save state to memory
  const isCollapsed = sidebar.classList.contains("collapsed");
  localStorage.setItem(
    "tmsSidebarState",
    isCollapsed ? "collapsed" : "expanded"
  );
}

// Toggle dropdown menu
function toggleDropdown() {
  const dropdown = document.getElementById("tmsDropdown");
  dropdown.classList.toggle("show");
}

// Close dropdown when clicking outside
document.addEventListener("click", function (event) {
  const dropdown = document.getElementById("tmsDropdown");
  const userProfile = document.querySelector(".tms-user-profile");

  if (!userProfile.contains(event.target)) {
    dropdown.classList.remove("show");
  }
});

// Mobile sidebar toggle
function toggleMobileSidebar() {
  const sidebar = document.getElementById("tmsSidebar");
  const overlay = document.querySelector(".tms-overlay");

  sidebar.classList.toggle("mobile-open");
  overlay.classList.toggle("show");
}

// Close mobile sidebar
function closeMobileSidebar() {
  const sidebar = document.getElementById("tmsSidebar");
  const overlay = document.querySelector(".tms-overlay");

  sidebar.classList.remove("mobile-open");
  overlay.classList.remove("show");
}

// Toggle submenu
function toggleSubmenu(element) {
  const sidebar = document.getElementById("tmsSidebar");

  // Don't open submenu if sidebar is collapsed
  if (sidebar.classList.contains("collapsed")) {
    return;
  }

  const navItem = element.closest(".tms-nav-item");
  const wasOpen = navItem.classList.contains("open");

  // Close all other submenus
  const allNavItems = document.querySelectorAll(".tms-nav-item.has-submenu");
  allNavItems.forEach((item) => {
    if (item !== navItem) {
      item.classList.remove("open");
    }
  });

  // Toggle current submenu
  navItem.classList.toggle("open");
}
