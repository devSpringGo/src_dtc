// DOM Ready
document.addEventListener('DOMContentLoaded', function () {
    // Sidebar toggle functionality
    const sidebarToggle = document.querySelector('.sidebar-toggle');
    const sidebarToggleMobile = document.querySelector('.sidebar-toggle-mobile');
    const sidebar = document.querySelector('.sidebar');
    const mainContent = document.querySelector('.main-content');
    const sidebarOverlay = document.querySelector('.sidebar-overlay');

    // Toggle sidebar collapsed/expanded
    if (sidebarToggle) {
        sidebarToggle.addEventListener('click', function () {
            sidebar.classList.toggle('collapsed');
            // Lưu trạng thái sidebar
            localStorage.setItem('sidebarCollapsed', sidebar.classList.contains('collapsed'));
        });
    }

    // Toggle sidebar trên mobile
    if (sidebarToggleMobile) {
        sidebarToggleMobile.addEventListener('click', function () {
            sidebar.classList.toggle('show');
            if (sidebarOverlay) {
                sidebarOverlay.classList.toggle('show');
            }
        });
    }

    // Đóng sidebar khi click vào overlay
    if (sidebarOverlay) {
        sidebarOverlay.addEventListener('click', function () {
            sidebar.classList.remove('show');
            sidebarOverlay.classList.remove('show');
        });
    }

    // Khôi phục trạng thái sidebar từ localStorage
    const sidebarCollapsed = localStorage.getItem('sidebarCollapsed') === 'true';
    if (sidebarCollapsed) {
        sidebar.classList.add('collapsed');
    }

    // Active menu item handling
    const navLinks = document.querySelectorAll('.nav-link');
    navLinks.forEach(link => {
        link.addEventListener('click', function (e) {
            navLinks.forEach(l => l.classList.remove('active'));
            this.classList.add('active');

            // Trên mobile, đóng sidebar sau khi chọn mục
            if (window.innerWidth < 992) {
                sidebar.classList.remove('show');
                if (sidebarOverlay) {
                    sidebarOverlay.classList.remove('show');
                }
            }
        });
    });

    // Xử lý sự kiện resize window
    window.addEventListener('resize', function () {
        // Trên desktop, đảm bảo sidebar không bị ẩn
        if (window.innerWidth >= 992) {
            sidebar.classList.remove('show');
            if (sidebarOverlay) {
                sidebarOverlay.classList.remove('show');
            }
        }
    });

    // Initialize tooltips
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });

    // Thêm tooltip cho sidebar khi collapsed
    function initSidebarTooltips() {
        const navLinks = document.querySelectorAll('.sidebar.collapsed .nav-link');
        navLinks.forEach(link => {
            link.setAttribute('data-bs-toggle', 'tooltip');
            link.setAttribute('data-bs-placement', 'right');
            link.setAttribute('data-bs-title', link.querySelector('span').textContent);
        });
    }

    // Gỡ tooltip khi sidebar expanded
    function removeSidebarTooltips() {
        const navLinks = document.querySelectorAll('.sidebar .nav-link');
        navLinks.forEach(link => {
            link.removeAttribute('data-bs-toggle');
            link.removeAttribute('data-bs-placement');
            link.removeAttribute('data-bs-title');
        });
    }

    // Theo dõi thay đổi class của sidebar
    const observer = new MutationObserver(function (mutations) {
        mutations.forEach(function (mutation) {
            if (mutation.attributeName === 'class') {
                if (sidebar.classList.contains('collapsed')) {
                    initSidebarTooltips();
                } else {
                    removeSidebarTooltips();
                }
            }
        });
    });

    observer.observe(sidebar, { attributes: true });

    // Khởi tạo tooltips nếu sidebar đang collapsed
    if (sidebar.classList.contains('collapsed')) {
        initSidebarTooltips();
    }
});