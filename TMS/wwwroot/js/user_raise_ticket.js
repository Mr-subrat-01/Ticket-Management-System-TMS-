$(function () {
    let selectedImages = [];
    const maxSize = 5 * 1024 * 1024;
    const allowedExtensions = ["png", "jpg", "jpeg"];
    const MAX_IMAGES = 3;
    const $dropZone = $('#dropZone');
    const $fileInput = $('#attachmentInput');
    const $preview = $('#preview');
    const $imageCount = $('#imageCount');

    // Initialize on page load
    initializePage();

    function initializePage() {
        fetchProjects();
        getCategories();
        getIssueTypes();
        // Setup event handlers
        setupEventHandlers();
    }

    function setupEventHandlers() {
        $("#category").on("change", function () {
            const selectedCategory = $(this).val();
            const $subcategory = $("#subcategory");
            $subcategory.html('<option value="">Select SubCategory</option>');
            if (parseInt(selectedCategory)) {
                $subcategory.prop("disabled", false);
            } else {
                $subcategory.prop("disabled", true);
                return;
            }
            $.ajax({
                url: `/tickets/subcategories/${selectedCategory}`,
                method: 'get',
                contentType: 'application/json',
                beforeSend: function () {
                    $('.loader').css('display', 'flex');
                },
                success: function (response) {
                    $('.loader').hide();
                    if (response && response.length > 0) {
                        response.forEach((item) => {
                            $subcategory.append(`<option value="${item.id}">${item.name}</option>`);
                        });
                    }
                },
                error: function (err) {
                    $('.loader').hide();
                    showNotification("An error occurred. Please try again later.", "danger");
                }
            });
           
        });
        // Description character count
        $("#description").on("input", function () {
            const length = $(this).val().length;
            const $charCount = $("#charCount");
            $charCount.text(`${length}/2000`);

            // Remove all classes first
            $charCount.removeClass('warning danger');

            if (length > 1999) {
                $charCount.addClass('danger');
            } else if (length > 1900) {
                $charCount.addClass('warning');
            }
        });

        // File input change event
        $("#files").on("change", function () {
            displayFilePreview(this.files);
        });

        // Form submission
        $("#newTicketForm").on("submit", function (e) {
            e.preventDefault();
            handleFormSubmit();
        });
    }
    function fetchProjects() {
        $.ajax({
            url: '/tickets/projects',
            method: 'get',
            contentType: 'application/json',
            beforeSend: function () {
                $('.loader').css('display', 'flex');
            },
            success: function (data) {
                $('.loader').hide();
                $('#project').html('<option value="">Select Project</option>');
                data.forEach(function (project) {
                    $('#project').append(`<option value="${project.id}">${project.projectName}</option>`);
                });
            },
            error: function (err) {
                $('.loader').hide();
                showNotification("An error occurred. Please try again later.", "danger");
            }
        });
    }
    function getCategories() {
        $.ajax({
            url: '/categories',
            method: 'GET',
            success: function (data) {
                $('#category').html('<option value="">Select Category</option>');
                data.forEach(function (category) {
                    $('#category').append(`<option value="${category.id}">${category.name}</option>`);
                });
            },
        })
    }

    function getIssueTypes() {
        $.ajax({
            url: '/issue_types',
            method: 'GET',
            success: function (data) {
                $('#issuetype').html('<option value="">Select IssueType</option>');
                data.forEach(function (item) {
                    $('#issuetype').append(`<option value="${item.id}">${item.name}</option>`);
                });
            },
        })
    }

    function displayFilePreview(files) {
        const $preview = $("#filePreview");
        $preview.html('');

        if (files.length === 0) return;

        Array.from(files).forEach(function (file, index) {
            const fileSize = (file.size / 1024).toFixed(2);
            const fileSizeText = fileSize < 1024 ? `${fileSize} KB` : `${(fileSize / 1024).toFixed(2)} MB`;

            const $item = $(`
                <div class="tms-file-item" data-index="${index}">
                    <span class="tms-file-name">${file.name}</span>
                    <span class="tms-file-size">${fileSizeText}</span>
                </div>
            `);

            $preview.append($item);
        });
    }

    function validateFiles(files) {
        if (files.length === 0) {
            showNotification("Attachment is required.", "danger");
            return false;
        }

        if (files.length > 3) {
            showNotification("Only 3 files are allowed.", "danger");
            return false;
        }

        for (let file of files) {
            const ext = file.name.split('.').pop().toLowerCase();

            if (!allowedExtensions.includes(ext)) {
                showNotification(`File ${file.name} has invalid extension`, 'danger');
                showNotification('Only png, jpg and jpeg files are allowed', 'danger');
                return false;
            }

            if (file.size > maxSize) {
                showNotification(`File ${file.name} exceeds 5MB`, "danger");
                return false;
            }
        }

        return true;
    }

    function handleFormSubmit() {
        const files = $("#attachmentInput")[0].files;

        // Validate files
        if (!validateFiles(files)) {
            return;
        }

        // Validate all required fields
        if (!$("#project").val()) {
            showNotification("Please select a project", "danger");
            return;
        }
        
        if(isDev && !$("#requester_id").val()){
            showNotification("Please select a requester", "danger");
            return;
        }

        if (!$("#category").val()) {
            showNotification("Please select a category", "danger");
            return;
        }

        if (!$("#subcategory").val()) {
            showNotification("Please select a subcategory", "danger");
            return;
        }

        // Prepare form data
        const formData = new FormData($("#newTicketForm")[0]);
        // Submit form
        $.ajax({
            url: '/tickets',
            method: 'post',
            processData: false,
            contentType: false,
            data: formData,
            beforeSend: function () {
                $("#tms-submit-btn").attr("disabled", true);
                $("#tms-submit-btn .btn-text").text("Please wait...");
                $('.tms-loader-overlay').css('display', 'flex');
            },
            success: function (response) {
                $('.tms-loader-overlay').hide();
                $("#tms-submit-btn").attr("disabled", false);
                $("#tms-submit-btn .btn-text").text("Raise Ticket");

                if (response.success) {
                    showNotification(response.message, "success");

                    // Reset form
                    $("#newTicketForm")[0].reset();
                    $("#filePreview").html('');
                    $("#charCount").text('0/500');
                    $("#subcategory").prop("disabled", true).html('<option value="">Select Subcategory</option>');

                    // Redirect after short delay
                    setTimeout(function () {
                        if(isDev){
                            window.location.href="/";
                        }else{
                            window.location.href ="/User/GetTickets";
                        }
                    }, 200);
                } else {
                    showNotification("An error occurred while creating the ticket", "danger");
                }
            },
            error: function (err) {
                $('.tms-loader-overlay').hide();
                console.log(err);
                $("#tms-submit-btn").attr("disabled", false);
                $("#tms-submit-btn .btn-text").text("Raise Ticket");

                if (err.responseText) {
                    showNotification(err.responseText, "danger");
                } else {
                    showNotification("An error occurred. Please try again later.", "danger");
                }
            }
        });
    }
    function updateUI() {
        $imageCount.text(`Images: ${selectedImages.length}/${MAX_IMAGES}`);
        $dropZone.toggleClass('custom-dropzone-disabled', selectedImages.length >= MAX_IMAGES);
    }
    function addImage(file) {
        if (selectedImages.length >= MAX_IMAGES) return showNotification(`Maximum ${MAX_IMAGES} images allowed!`, 'danger');
        if (!file.type.startsWith('image/')) return showNotification('Only image files!', 'danger');

        const ext = file.name.split('.').pop().toLowerCase();
        if (!allowedExtensions.includes(ext)) return showNotification(`Only ${allowedExtensions.join(', ').toUpperCase()} allowed!`, 'danger');
        if (file.size > maxSize) return showNotification(`"${file.name}" exceeds 5MB limit!`, 'danger');

        const reader = new FileReader();
        reader.onload = e => {
            selectedImages.push({ file, url: e.target.result });
            renderImages();
        };
        reader.readAsDataURL(file);
    }
    function renderImages() {
        //<img src="${img.url}" class="card-img-top custom-img-preview">
        $preview.html(selectedImages.map((img, i) => `
        <div class="col">
            <div class="card h-100 position-relative">
                <button type="button" class="custom-remove-btn" data-index="${i}"><i class="fa-solid fa-circle-xmark"></i></button>
                <div class="card-body p-2">
                    <p class="card-text small text-center text-truncate mb-0" title="${img.file.name}">${img.file.name}</p>
                    <p class="card-text small text-center text-muted mb-0">${(img.file.size / 1024).toFixed(2)} KB</p>
                </div>
            </div>
        </div>
    `).join(''));
        updateUI();
        updateFileInput();
    }
    function updateFileInput() {
        const dt = new DataTransfer();
        selectedImages.forEach(img => dt.items.add(img.file));
        $fileInput[0].files = dt.files;
    }
    function handleFiles(files) {
        if (files.length + selectedImages.length > MAX_IMAGES) {
            return showNotification(`You can only add ${MAX_IMAGES} images total.`, 'danger');
        }
        $.each(files, (i, file) => addImage(file));
    }
    $(document).on('click', '.custom-remove-btn', e => {
        selectedImages.splice($(e.target).data('index'), 1);
        renderImages();
    }).on('dragenter dragover dragleave drop', e => e.preventDefault() && e.stopPropagation())
        .on('paste', e => {
            const files = e.originalEvent.clipboardData?.files;
            if (files?.length) {
                e.preventDefault();
                handleFiles(files);
            }
     });
    $fileInput.on('change', function () { handleFiles(this.files); });
    $dropZone.on('click', e => {
        e.preventDefault();
        selectedImages.length < MAX_IMAGES && $fileInput.click();
    }).on('dragenter dragover', e => {
        e.preventDefault();
        selectedImages.length < MAX_IMAGES && $dropZone.addClass('drag-active');
    }).on('dragleave drop', e => {
        e.preventDefault();
        $dropZone.removeClass('drag-active');
        e.type === 'drop' && handleFiles(e.originalEvent.dataTransfer.files);
    });
});