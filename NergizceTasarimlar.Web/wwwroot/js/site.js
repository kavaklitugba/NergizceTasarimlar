/* ============================================
   NERGİZCE TASARIMLAR - SITE JS
   ============================================ */

document.addEventListener('DOMContentLoaded', function () {

    // ======= Aktif nav-link highlight =======
    const currentPath = window.location.pathname.toLowerCase();
    document.querySelectorAll('.nav-link').forEach(link => {
        const href = (link.getAttribute('href') || '').toLowerCase();
        if (href !== '/' && href.length > 1 && currentPath.startsWith(href)) {
            link.classList.add('active');
        }
    });

    // ======= Cookie Banner =======
    const cookieBanner = document.getElementById('cookieBanner');
    if (cookieBanner && !localStorage.getItem('cookieConsent')) {
        cookieBanner.classList.remove('d-none');
    }

    // ======= Image lazy load fallback =======
    document.querySelectorAll('img[loading="lazy"]').forEach(img => {
        img.addEventListener('error', function () {
            this.src = '/images/site/placeholder.png';
            this.alt = 'Resim yüklenemedi';
        });
    });

    // ======= Smooth scroll =======
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            const target = document.querySelector(this.getAttribute('href'));
            if (target) {
                e.preventDefault();
                target.scrollIntoView({ behavior: 'smooth', block: 'start' });
            }
        });
    });

    // ======= Navbar scroll effect =======
    const navbar = document.querySelector('.navbar');
    if (navbar) {
        window.addEventListener('scroll', () => {
            if (window.scrollY > 50) {
                navbar.style.boxShadow = '0 4px 30px rgba(232,93,138,0.2)';
            } else {
                navbar.style.boxShadow = '0 2px 20px rgba(232,93,138,0.1)';
            }
        });
    }

    // ======= Product card hover effect =======
    document.querySelectorAll('.product-card').forEach(card => {
        card.addEventListener('mouseenter', function() {
            this.style.transition = 'transform 0.3s ease, box-shadow 0.3s ease';
        });
    });

    // ======= Alert auto-dismiss =======
    document.querySelectorAll('.alert-success-custom, .alert-danger-custom').forEach(alert => {
        setTimeout(() => {
            alert.style.transition = 'opacity 0.5s ease';
            alert.style.opacity = '0';
            setTimeout(() => alert.remove(), 500);
        }, 5000);
    });
});

// ======= Cookie Functions =======
function acceptCookies() {
    localStorage.setItem('cookieConsent', 'accepted');
    hideCookieBanner();
}

function rejectCookies() {
    localStorage.setItem('cookieConsent', 'rejected');
    hideCookieBanner();
}

function hideCookieBanner() {
    const banner = document.getElementById('cookieBanner');
    if (banner) {
        banner.style.transition = 'opacity 0.3s ease';
        banner.style.opacity = '0';
        setTimeout(() => banner.classList.add('d-none'), 300);
    }
}

// ======= Image Preview (Form Upload) =======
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

// ======= Gallery Main Image Change =======
function changeMainImage(thumb, src) {
    const mainImg = document.getElementById('mainImage');
    if (mainImg) mainImg.src = src;
    document.querySelectorAll('.gallery-thumb').forEach(t => t.classList.remove('active'));
    thumb.classList.add('active');
}
