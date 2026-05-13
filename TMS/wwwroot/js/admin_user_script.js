$(function () {
  fetchUsers();
  getGroups();
  $("#togglePassword").on("click", function () {
    const passwordInput = $("#password");
    const type =
      passwordInput.attr("type") === "password" ? "text" : "password";
    passwordInput.attr("type", type);
    $(this).html(
      type === "password"
        ? '<i class="fa fa-eye"></i>'
        : '<i class="fa-solid fa-eye-slash"></i>'
    );
  });
  $(document).on("click", "#user-add-btn", function () {
    $("#userForm").modal("show");
    $("#userOPForm")[0].reset();
    $("#userFormTitle").text("Add New User");
    $("#form-btn-text").text("Add");
    $("#user_id").val("");
    $("#passowrd-box").show();
    $("#password").attr("required", true);
    $("#email-box").removeClass("col-md-12");
    // getGroups();
  });
  $("#userOPForm").on("submit", (e) => {
    e.preventDefault();
    $(".error-text").text("");
    $("button[type='submit']").attr("disabled", true);
    $("#form-btn-text").text("Please wait...");
    const userData = {
      fullName: $("#full_name").val().trim(),
      email: $("#email").val().trim(),
      phone: $("#phone").val().trim(),
      roleId: $("#role_id").val(),
      deptId: $("#dept_id").val(),
      isActive: $("#is_active").is(":checked"),
    };
    if ($("#user_id").val()) {
      userData.id = $("#user_id").val();
    } else {
      userData.password = $("#password").val();
    }
    insertOrUpdateUser(userData);
  });

  function insertOrUpdateUser(userData) {
    $.ajax({
      url: "/root/users",
      type: userData.id ? "PUT" : "POST",
      data: JSON.stringify(userData),
      contentType: "application/json",
      success: function (response) {
        $("button[type='submit']").attr("disabled", false);
        $("#form-btn-text").text(userData.id ? "Update" : "Add");
        if (response.success) {
          $("#userOPForm")[0].reset();
          $("#userForm").modal("hide");
          fetchUsers();
          showNotification(response.message, "success");
        }
      },
      error: function (err) {
        console.error(err);
        $("button[type='submit']").attr("disabled", false);
        $("#form-btn-text").text(userData.id ? "Update" : "Add");
        if (err.responseText) {
          showNotification(err.responseText, "danger");
        } else {
          showNotification(
            "An error occurred. Please try again later.",
            "danger"
          );
        }
      },
    });
  }

  function fetchUsers(page = 1, pageSize = 10, searchText = "") {
    $.ajax({
      url: "/root/users",
      data: { page: page, pageSize: pageSize, search_text: searchText },
      type: "GET",
      beforeSend: function () {
        $(".loader").css("display", "flex");
      },
      success: function (response) {
        $(".loader").hide();
        $("#userTableBody").html("");
        console.log(response);
        let row = "";
        if (response.users.length == 0) {
          $("#userTableBody").html(
            '<tr><td colspan="8" class="text-center">No users found.</td></tr>'
          );
          return;
        }
        $("#currentPage").text(response.pegination.pageNumber);
        $("#totalPages").text(response.pegination.totalPages);
        $("#pageSize").val(response.pegination.pageSize);
        if (response.pegination.pageNumber <= 1) {
          $("#prevPage").attr("disabled", true);
        } else {
          $("#prevPage").attr("disabled", false);
        }
        if (response.pegination.pageNumber >= response.pegination.totalPages) {
          $("#nextPage").attr("disabled", true);
        } else {
          $("#nextPage").attr("disabled", false);
        }
        response.users.forEach((user, index) => {
          let sl =
            response.pegination.pageSize *
              (response.pegination.pageNumber - 1) +
            index +
            1;
          row = `<tr>
                        <th scope="row">${sl}</th>
                        <td>${user.fullName}</td>
                        <td>${user.email}</td>
                        <td>${user.phone}</td>
                        <td>${user.roleName}</td>
                        <td>${
                          user.departmentName ? user.departmentName : "NaN"
                        }</td>
                        <td>${new Date(user.createdAt).toLocaleString(
                          "hi-IN"
                        )}</td>
                        <td>
                            <span class="${
                              user.isActive
                                ? "tms-badge-active"
                                : "tms-badge-inactive"
                            }">
                                ${user.isActive ? "Active" : "InActive"}
                            </span>
                        </td>
                        <td class="d-flex gap-2">
                            <button class="tms-btn edit-btn" data-id=${
                              user.id
                            }><i class="fa-solid fa-pen-to-square"></i></button>
                            <button class="tms-btn delete-btn" data-id=${
                              user.id
                            }><i class="fa-solid fa-trash"></i></button>
                        </td>
                    </tr>`;
          $("#userTableBody").append(row);
        });
      },
      error: function (err) {
        $(".loader").hide();
        console.error(err);
        $("#userTableBody").html(
          '<tr><td colspan="8" class="text-center text-danger">An error occurred. Please try again later.</td></tr>'
        );
      },
    });
  }

  $(document).on("click", ".edit-btn", function () {
    const userId = $(this).data("id");
    $("#userForm").modal("show");
    $("#userOPForm")[0].reset();
    $("#userFormTitle").text("Edit User");
    $("#form-btn-text").text("Update");
    $("#passowrd-box").hide();
    $("#password").attr("required", false);
    $("#email-box").addClass("col-md-12");
    $("#user_id").val(userId);
    $.ajax({
      url: `/root/users/${userId}`,
      type: "GET",
      contentType: "application/json",
      success: function (response) {
        if (response) {
          $("#full_name").val(response.fullName);
          $("#email").val(response.email);
          $("#phone").val(response.phone);
          $("#role_id").val(response.roleId);
          $("#dept_id").val(response.deptId);
          $("#is_active").prop("checked", response.isActive);
        }
      },
      error: function (err) {
        if (err.responseText) {
          showNotification(err.responseText, "danger");
        } else {
          showNotification(
            "An error occurred. Please try again later.",
            "danger"
          );
        }
      },
    });
  });

  $(document).on("click", ".delete-btn", function () {
    const userId = $(this).data("id");
    $("#deleteModal").data("id", userId).modal("show");
  });

  $("#delete-btn-on-submit").on("click", function () {
    const userId = $("#deleteModal").data("id");
    $(this).attr("disabled", true);
    $(this).text("Please wait...");
    $.ajax({
      url: `/root/users/${userId}`,
      type: "DELETE",
      contentType: "application/json",
      success: function (response) {
        $("#delete-btn-on-submit").attr("disabled", false);
        $("#delete-btn-on-submit").text("Delete");
        $("#deleteModal").modal("hide");
        if (response.success) {
          fetchUsers();
          showNotification(response.message, "success");
        }
      },
      error: function (err) {
          $("#delete-btn-on-submit").attr("disabled", false);
          $("#delete-btn-on-submit").text("Delete");
          $("#categoryDeleteModal").modal("hide");
          if (err.responseJSON && err.responseJSON.message) {
              showNotification(err.responseJSON.message, "danger");
          }
          else {
              showNotification("An error occurred. Please try again later.", "danger");
          }
      },
    });
  });
  function getGroups() {
    $("#dept_id").html("<option selected>Select One</option>");
    $.ajax({
      url: "/active_assignment_groups",
      method: "GET",
      beforeSend: function () {
        $(".loader").css("display", "flex");
      },
      success: function (data) {
        $(".loader").hide();
        let row = "";
        data.forEach(function (group, i) {
          $("#dept_id").append(
            `<option value="${group.id}">${group.name}</option>`
          );
        });
      },
    });
  }

  $(document).on("click", "#prevPage", goToPrev);
  $(document).on("click", "#nextPage", goToNext);

  $(document).on("click", "#searchBtn", function () {
    const searchText = $("#searchInput").val().trim();
    const pageSize = parseInt($("#pageSize").val());
    fetchUsers(1, pageSize, searchText);
  });
  $(document).on("click", "#clearSearchBtn", function () {
    $("#searchInput").val("");
    $("#pageSize").val(10);
    fetchUsers();
  });
  $(document).on("change", "#pageSize", function () {
    const pageSize = parseInt($(this).val());
    const searchText = $("#searchInput").val().trim();
    fetchUsers(1, pageSize, searchText);
  });
  function goToPrev() {
    const currentPage = parseInt($("#currentPage").text());
    const pageSize = parseInt($("#pageSize").val());
    const searchText = $("#searchInput").val().trim();
    if (currentPage > 1) {
      fetchUsers(currentPage - 1, pageSize, searchText);
    }
  }
  function goToNext() {
    const currentPage = parseInt($("#currentPage").text());
    const pageSize = parseInt($("#pageSize").val());
    const searchText = $("#searchInput").val().trim();
    if (currentPage < parseInt($("#totalPages").text())) {
      fetchUsers(currentPage + 1, pageSize, searchText);
    }
  }
});
