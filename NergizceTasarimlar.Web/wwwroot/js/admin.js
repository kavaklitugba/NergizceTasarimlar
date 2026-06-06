/* ============================================
   NERGİZCE TASARIMLAR - ADMIN JS
   ============================================ */

document.addEventListener('DOMContentLoaded', function () {

    // ======= Alert Auto Dismiss =======
    document.querySelectorAll('.alert.alert-success, .alert.alert-danger').forEach(alert => {
        setTimeout(() => {
            const bsAlert = new bootstrap.Alert(alert);
            bsAlert.close();
        }, 4000);
    });

    // ======= Color picker sync =======
    const colorPicker = document.getElementById('colorPicker');
    const colorText = document.getElementById('colorText');
    if (colorPicker && colorText) {
        colorPicker.addEventListener('input', () => { colorText.value = colorPicker.value; });
        colorText.addEventListener('input', () => {
            if (/^#[0-9A-Fa-f]{6}$/.test(colorText.value)) {
                colorPicker.value = colorText.value;
            }
        });
    }

    // ======= Drag & Drop for image upload =======
    const dropZone = document.getElementById('dropZone');
    const imageInput = document.getElementById('imageInput') || document.getElementById('newImages');
    if (dropZone && imageInput) {
        dropZone.addEventListener('dragover', e => {
            e.preventDefault();
            dropZone.style.borderColor = '#E85D8A';
            dropZone.style.background = '#FDE8F0';
        });
        dropZone.addEventListener('dragleave', () => {
            dropZone.style.borderColor = '';
            dropZone.style.background = '';
        });
        dropZone.addEventListener('drop', e => {
            e.preventDefault();
            dropZone.style.borderColor = '';
            dropZone.style.background = '';
            imageInput.files = e.dataTransfer.files;
            previewMultiple(imageInput);
        });
    }

    // ======= Sidebar active on small screens =======
    // Close sidebar when clicking outside on mobile
    document.addEventListener('click', function(e) {
        const sidebar = document.getElementById('adminSidebar');
        if (sidebar && window.innerWidth <= 576) {
            if (!sidebar.contains(e.target) && !e.target.classList.contains('topbar-toggle')) {
                sidebar.classList.remove('open');
            }
        }
    });

    // ======= Table row click to open detail =======
    document.querySelectorAll('.admin-table tbody tr[data-href]').forEach(row => {
        row.style.cursor = 'pointer';
        row.addEventListener('click', function(e) {
            if (!e.target.closest('button, a, form')) {
                window.location = this.dataset.href;
            }
        });
    });
});

// ======= Sidebar Toggle =======
function toggleSidebar() {
    const sidebar = document.getElementById('adminSidebar');
    if (window.innerWidth <= 576) {
        sidebar.classList.toggle('open');
    } else {
        const isCollapsed = sidebar.style.width === '70px';
        sidebar.style.width = isCollapsed ? '260px' : '70px';
        document.querySelector('.admin-main').style.marginLeft = isCollapsed ? '260px' : '70px';
        // Toggle text visibility
        document.querySelectorAll('.nav-section-title, .sidebar-link span, .sidebar-logo span, .badge-count').forEach(el => {
            el.style.display = isCollapsed ? '' : 'none';
        });
    }
}

// ======= Image Preview Helpers =======
function previewImg(input, previewId) {
    const preview = document.getElementById(previewId);
    if (input.files && input.files[0] && preview) {
        const reader = new FileReader();
        reader.onload = e => {
            preview.src = e.target.result;
            preview.classList.remove('d-none');
        };
        reader.readAsDataURL(input.files[0]);
    }
}

function previewMultiple(input) {
    const grid = document.getElementById('imagePreviewGrid');
    if (!grid) return;
    grid.innerHTML = '';
    Array.from(input.files).forEach((file, i) => {
        const reader = new FileReader();
        reader.onload = e => {
            const div = document.createElement('div');
            div.className = 'preview-item';
            div.innerHTML = `
                <img src="${e.target.result}" />
                <span>${i === 0 ? '<i class="fas fa-star text-warning me-1"></i>Ana Resim' : 'Resim ' + (i + 1)}</span>`;
            grid.appendChild(div);
        };
        reader.readAsDataURL(file);
    });
}

// ======= Confirm Delete =======
function confirmDelete(message) {
    return confirm(message || 'Bu öğeyi silmek istediğinizden emin misiniz?');
}
