/* ============================================
   ShopHub - Main JavaScript
   ============================================ */

/ /
// State Management (Server-Side Only)
// ============================================
const state = {
    cart: [],
    wishlist: [],
    user: null,
    language: 'en',
    country: { code: 'SA', currency: 'SAR' }
};

// Verify that global data variables are defined
if (typeof productsData === 'undefined') {
    console.warn('[Data] productsData is not defined - using empty array');
    window.productsData = [];
}

if (typeof categoriesData === 'undefined') {
    console.warn('[Data] categoriesData is not defined - using empty array');
    window.categoriesData = [];
}

// Utility Functions
const utils = {
    // Format price with currency
    formatPrice(price, currency = state.country.currency) {
        const formatter = new Intl.NumberFormat(state.language === 'ar' ? 'ar-SA' : 'en-US', {
            style: 'currency',
            currency: currency,
            minimumFractionDigits: 0,
            maximumFractionDigits: 2
        });
        return formatter.format(price);
    },

    // Format date
    formatDate(dateString) {
        const date = new Date(dateString);
        return date.toLocaleDateString(state.language === 'ar' ? 'ar-SA' : 'en-US', {
            year: 'numeric',
            month: 'long',
            day: 'numeric'
        });
    },

    // Generate unique ID
    generateId() {
        return Date.now().toString(36) + Math.random().toString(36).substr(2);
    },

    // Debounce function
    debounce(func, wait) {
        let timeout;
        return function executedFunction(...args) {
            const later = () => {
                clearTimeout(timeout);
                func(...args);
            };
            clearTimeout(timeout);
            timeout = setTimeout(later, wait);
        };
    },

    // Show toast notification
    showToast(message, type = 'success') {
        const toast = document.createElement('div');
        toast.className = `toast toast-${type}`;
        toast.innerHTML = `
            <i class="fas ${type === 'success' ? 'fa-check-circle' : type === 'error' ? 'fa-times-circle' : 'fa-info-circle'}"></i>
            <span>${message}</span>
        `;

        document.body.appendChild(toast);

        setTimeout(() => toast.classList.add('show'), 10);
        setTimeout(() => {
            toast.classList.remove('show');
            setTimeout(() => toast.remove(), 300);
        }, 3000);
    }
};

// Cart Functions
const cart = {
    add(productId, quantity = 1, variant = null) {
        const product = productsData.find(p => p.id === productId);
        if (!product) return;

        const existingItem = state.cart.find(item => 
            item.productId === productId && item.variant === variant
        );

        if (existingItem) {
            existingItem.quantity += quantity;
        } else {
            state.cart.push({
                id: utils.generateId(),
                productId,
                quantity,
                variant,
                addedAt: new Date().toISOString()
            });
        }

        utils.showToast(
            state.language === 'ar' ? 'تمت الإضافة إلى السلة' : 'Added to cart',
            'success'
        );
    },

    remove(itemId) {
        state.cart = state.cart.filter(item => item.id !== itemId);
        utils.showToast(
            state.language === 'ar' ? 'تم الحذف من السلة' : 'Removed from cart',
            'success'
        );
    },

    updateQuantity(itemId, quantity) {
        const item = state.cart.find(item => item.id === itemId);
        if (item) {
            if (quantity <= 0) {
                this.remove(itemId);
            } else {
                item.quantity = quantity;
            }
        }
    },

    getTotal() {
        return state.cart.reduce((total, item) => {
            const product = productsData.find(p => p.id === item.productId);
            if (product) {
                const price = product.salePrice || product.price;
                return total + (price * item.quantity);
            }
            return total;
        }, 0);
    },

    updateMiniCart() {
        // Update only the mini cart dropdown (NOT the header count badge)
        const miniCartItems = document.querySelector('.mini-cart-items');
        const miniCartTotal = document.querySelector('.mini-cart-total-value');
        const miniCartEmpty = document.querySelector('.mini-cart-empty');

        if (!miniCartItems) return;

        if (state.cart.length === 0) {
            miniCartItems.style.display = 'none';
            if (miniCartEmpty) miniCartEmpty.style.display = 'block';
            if (miniCartTotal) miniCartTotal.textContent = utils.formatPrice(0);
            return;
        }

        miniCartItems.style.display = 'block';
        if (miniCartEmpty) miniCartEmpty.style.display = 'none';

        miniCartItems.innerHTML = state.cart.map(item => {
            const product = productsData.find(p => p.id === item.productId);
            if (!product) return '';

            const price = product.salePrice || product.price;
            return `
                <div class="mini-cart-item" data-id="${item.id}">
                    <img src="${product.image}" alt="${product.name}" class="mini-cart-item-img">
                    <div class="mini-cart-item-info">
                        <div class="mini-cart-item-name">${state.language === 'ar' ? product.nameAr : product.name}</div>
                        <div class="mini-cart-item-price">${utils.formatPrice(price)}</div>
                        <div class="mini-cart-item-qty">Qty: ${item.quantity}</div>
                    </div>
                    <button class="mini-cart-item-remove" onclick="cart.remove('${item.id}')">
                        <i class="fas fa-times"></i>
                    </button>
                </div>
            `;
        }).join('');

        if (miniCartTotal) {
            miniCartTotal.textContent = utils.formatPrice(this.getTotal());
        }
    }
};

// Wishlist Functions
const wishlist = {
    toggle(productId) {
        const index = state.wishlist.indexOf(productId);

        if (index === -1) {
            state.wishlist.push(productId);
            utils.showToast(
                state.language === 'ar' ? 'تمت الإضافة إلى المفضلة' : 'Added to wishlist',
                'success'
            );
        } else {
            state.wishlist.splice(index, 1);
            utils.showToast(
                state.language === 'ar' ? 'تم الحذف من المفضلة' : 'Removed from wishlist',
                'success'
            );
        }

        this.updateUI();
    },

    isInWishlist(productId) {
        return state.wishlist.includes(productId);
    },

    updateUI() {
        // Update wishlist buttons only (NOT the header count badge)
        document.querySelectorAll('.wishlist-btn').forEach(btn => {
            const productId = parseInt(btn.dataset.productId);
            if (this.isInWishlist(productId)) {
                btn.classList.add('active');
                btn.innerHTML = '<i class="fas fa-heart"></i>';
            } else {
                btn.classList.remove('active');
                btn.innerHTML = '<i class="far fa-heart"></i>';
            }
        });
    }
};

// Language Functions
const language = {
    set(lang) {
        state.language = lang;
        localStorage.setItem('language', lang);
        
        // Update direction
        document.documentElement.dir = lang === 'ar' ? 'rtl' : 'ltr';
        document.documentElement.lang = lang;
        
        // Update text content
        this.updateContent();
        
        // Reload page to apply changes (for simplicity)
        location.reload();
    },

    updateContent() {
        // This would update all text content based on language
        // For simplicity, we're just setting the direction
    },

    getText(key) {
        const translations = {
            en: {
                home: 'Home',
                shop: 'Shop',
                cart: 'Cart',
                wishlist: 'Wishlist',
                account: 'Account',
                login: 'Login',
                register: 'Register',
                logout: 'Logout',
                search: 'Search for products...',
                addToCart: 'Add to Cart',
                buyNow: 'Buy Now',
                outOfStock: 'Out of Stock',
                inStock: 'In Stock',
                price: 'Price',
                quantity: 'Quantity',
                subtotal: 'Subtotal',
                total: 'Total',
                shipping: 'Shipping',
                checkout: 'Checkout',
                continueShopping: 'Continue Shopping',
                emptyCart: 'Your cart is empty',
                emptyWishlist: 'Your wishlist is empty',
                filter: 'Filter',
                sort: 'Sort by',
                category: 'Category',
                brand: 'Brand',
                priceRange: 'Price Range',
                rating: 'Rating',
                reviews: 'Reviews',
                description: 'Description',
                specifications: 'Specifications',
                relatedProducts: 'Related Products',
                newsletter: 'Subscribe to our newsletter',
                followUs: 'Follow Us',
                paymentMethods: 'Payment Methods',
                allRightsReserved: 'All Rights Reserved',
                privacyPolicy: 'Privacy Policy',
                termsOfService: 'Terms of Service',
                contactUs: 'Contact Us',
                aboutUs: 'About Us',
                faq: 'FAQ',
                shippingInfo: 'Shipping Info',
                returns: 'Returns',
                trackOrder: 'Track Order',
                myAccount: 'My Account',
                myOrders: 'My Orders',
                myWishlist: 'My Wishlist',
                addresses: 'Addresses',
                settings: 'Settings'
            },
            ar: {
                home: 'الرئيسية',
                shop: 'المتجر',
                cart: 'السلة',
                wishlist: 'المفضلة',
                account: 'حسابي',
                login: 'تسجيل الدخول',
                register: 'إنشاء حساب',
                logout: 'تسجيل الخروج',
                search: 'ابحث عن المنتجات...',
                addToCart: 'أضف للسلة',
                buyNow: 'اشتري الآن',
                outOfStock: 'غير متوفر',
                inStock: 'متوفر',
                price: 'السعر',
                quantity: 'الكمية',
                subtotal: 'المجموع الفرعي',
                total: 'الإجمالي',
                shipping: 'الشحن',
                checkout: 'إتمام الشراء',
                continueShopping: 'متابعة التسوق',
                emptyCart: 'سلة التسوق فارغة',
                emptyWishlist: 'قائمة المفضلة فارغة',
                filter: 'تصفية',
                sort: 'ترتيب حسب',
                category: 'الفئة',
                brand: 'العلامة التجارية',
                priceRange: 'نطاق السعر',
                rating: 'التقييم',
                reviews: 'التقييمات',
                description: 'الوصف',
                specifications: 'المواصفات',
                relatedProducts: 'منتجات مشابهة',
                newsletter: 'اشترك في النشرة الإخبارية',
                followUs: 'تابعنا',
                paymentMethods: 'طرق الدفع',
                allRightsReserved: 'جميع الحقوق محفوظة',
                privacyPolicy: 'سياسة الخصوصية',
                termsOfService: 'شروط الخدمة',
                contactUs: 'اتصل بنا',
                aboutUs: 'من نحن',
                faq: 'الأسئلة الشائعة',
                shippingInfo: 'معلومات الشحن',
                returns: 'الإرجاع',
                trackOrder: 'تتبع الطلب',
                myAccount: 'حسابي',
                myOrders: 'طلباتي',
                myWishlist: 'مفضلتي',
                addresses: 'العناوين',
                settings: 'الإعدادات'
            }
        };

        return translations[state.language]?.[key] || key;
    }
};

// Header Functions
const header = {
    init() {
        this.stickyHeader();
        this.mobileMenu();
        this.dropdowns();
        this.search();
        this.categoryDropdown();
    },

    categoryDropdown() {
        const categoryBtn = document.getElementById('categoryBtn');
        const categoryMenu = document.getElementById('categoryMenu');
        const categoryItems = document.querySelectorAll('.search-category-item');
        const selectedCategory = document.getElementById('selectedCategory');

        if (!categoryBtn || !categoryMenu) return;

        // Toggle dropdown on click
        categoryBtn.addEventListener('click', function(e) {
            e.stopPropagation();
            categoryMenu.classList.toggle('active');
        });

        // Handle category selection
        categoryItems.forEach(item => {
            item.addEventListener('click', function() {
                // Remove active class from all items
                categoryItems.forEach(i => i.classList.remove('active'));
                // Add active class to selected item
                this.classList.add('active');
                // Update button text - get the span text (not the icon)
                if (selectedCategory) {
                    const spanEl = this.querySelector('span');
                    if (spanEl) {
                        selectedCategory.textContent = spanEl.textContent;
                    }
                }
                // Close dropdown
                categoryMenu.classList.remove('active');
            });
        });

        // Close dropdown when clicking outside
        document.addEventListener('click', function(e) {
            if (!e.target.closest('.search-category')) {
                categoryMenu.classList.remove('active');
            }
        });
    },

    stickyHeader() {
        const header = document.querySelector('.header');
        if (!header) return;

        let lastScroll = 0;

        window.addEventListener('scroll', () => {
            const currentScroll = window.pageYOffset;
            
            if (currentScroll > 100) {
                header.classList.add('sticky');
                document.body.classList.add('header-sticky');
            } else {
                header.classList.remove('sticky');
                document.body.classList.remove('header-sticky');
            }

            lastScroll = currentScroll;
        });
    },

    mobileMenu() {
        const toggle = document.querySelector('.mobile-menu-toggle');
        const menu = document.querySelector('.mobile-menu');
        const overlay = document.querySelector('.mobile-menu-overlay');
        const close = document.querySelector('.mobile-menu-close');

        if (!toggle || !menu) return;

        toggle.addEventListener('click', () => {
            toggle.classList.toggle('active');
            menu.classList.toggle('active');
            if (overlay) overlay.classList.toggle('active');
            document.body.style.overflow = menu.classList.contains('active') ? 'hidden' : '';
        });

        if (close) {
            close.addEventListener('click', () => {
                toggle.classList.remove('active');
                menu.classList.remove('active');
                if (overlay) overlay.classList.remove('active');
                document.body.style.overflow = '';
            });
        }

        if (overlay) {
            overlay.addEventListener('click', () => {
                toggle.classList.remove('active');
                menu.classList.remove('active');
                overlay.classList.remove('active');
                document.body.style.overflow = '';
            });
        }
    },

    dropdowns() {
        // Handle dropdown menus
        document.querySelectorAll('.dropdown-toggle').forEach(toggle => {
            toggle.addEventListener('click', (e) => {
                e.preventDefault();
                const dropdown = toggle.closest('.dropdown');
                dropdown.classList.toggle('active');
            });
        });

        // Close dropdowns when clicking outside
        document.addEventListener('click', (e) => {
            if (!e.target.closest('.dropdown')) {
                document.querySelectorAll('.dropdown.active').forEach(dropdown => {
                    dropdown.classList.remove('active');
                });
            }
        });
    },

    search() {
        const searchInput = document.querySelector('.search-input');
        const searchResults = document.querySelector('.search-results');

        if (!searchInput) return;

        searchInput.addEventListener('input', utils.debounce((e) => {
            const query = e.target.value.toLowerCase().trim();
            
            if (query.length < 2) {
                if (searchResults) searchResults.style.display = 'none';
                return;
            }

            const results = productsData.filter(product => 
                product.name.toLowerCase().includes(query) ||
                product.nameAr?.includes(query) ||
                product.category.toLowerCase().includes(query)
            ).slice(0, 5);

            if (searchResults) {
                searchResults.innerHTML = results.map(product => `
                    <a href="product-details.html?id=${product.id}" class="search-result-item">
                        <img src="${product.image}" alt="${product.name}">
                        <div class="search-result-info">
                            <div class="search-result-name">${state.language === 'ar' ? product.nameAr : product.name}</div>
                            <div class="search-result-price">${utils.formatPrice(product.salePrice || product.price)}</div>
                        </div>
                    </a>
                `).join('');
                searchResults.style.display = 'block';
            }
        }, 300));

        // Close search results when clicking outside
        document.addEventListener('click', (e) => {
            if (searchResults && !e.target.closest('.header-search')) {
                searchResults.style.display = 'none';
            }
        });
    }
};

// Footer Functions
const footer = {
    init() {
        this.backToTop();
        this.newsletter();
    },

    backToTop() {
        const btn = document.querySelector('.back-to-top');
        if (!btn) return;

        window.addEventListener('scroll', () => {
            if (window.pageYOffset > 300) {
                btn.classList.add('visible');
            } else {
                btn.classList.remove('visible');
            }
        });

        btn.addEventListener('click', () => {
            window.scrollTo({
                top: 0,
                behavior: 'smooth'
            });
        });
    },

    newsletter() {
        const form = document.querySelector('.footer-newsletter-form');
        if (!form) return;

        form.addEventListener('submit', (e) => {
            e.preventDefault();
            const email = form.querySelector('input[type="email"]').value;
            
            if (email) {
                utils.showToast(
                    state.language === 'ar' ? 'تم الاشتراك بنجاح!' : 'Successfully subscribed!',
                    'success'
                );
                form.reset();
            }
        });
    }
};


// Initialize on DOM load
document.addEventListener('DOMContentLoaded', () => {
    // 1. Set initial direction based on language
    if (state.language === 'ar') {
        document.documentElement.dir = 'rtl';
        document.documentElement.lang = 'ar';
    }

    // 2. Initialize components
    header.init();
    footer.init();

    // ============================================
    // 🔒 حماية عدادات الـ Header من التصفير
    // ============================================
    const protectCounts = () => {
        const counts = {
            'cartCount': document.getElementById('cartCount'),
            'wishlistCount': document.getElementById('wishlistCount')
        };

        const restore = (el) => {
            if (!el) return;
            const serverVal = el.getAttribute('data-server-count');
            // إذا وجدنا قيمة من السيرفر والرقم الحالي مختلف، نرجعه لأصله
            if (serverVal !== null && el.textContent !== serverVal) {
                el.textContent = serverVal;
            }
            // إجبار العنصر على الظهور وعدم الاختفاء
            el.style.setProperty('display', 'flex', 'important');
            el.style.setProperty('visibility', 'visible', 'important');
            el.style.setProperty('opacity', '1', 'important');
        };

        // إنشاء مراقب (Observer) يمنع أي سكريبت من تغيير الرقم
        const observer = new MutationObserver((mutations) => {
            mutations.forEach(() => {
                // نعطل المراقب مؤقتاً عشان ميعملش Infinite Loop أثناء التصليح
                observer.disconnect();
                restore(counts.cartCount);
                restore(counts.wishlistCount);
                // نعيد تشغيل المراقب
                startObserving();
            });
        });

        const startObserving = () => {
            if (counts.cartCount) observer.observe(counts.cartCount, { childList: true, characterData: true });
            if (counts.wishlistCount) observer.observe(counts.wishlistCount, { childList: true, characterData: true });
        };

        // تشغيل الحماية لأول مرة
        restore(counts.cartCount);
        restore(counts.wishlistCount);
        startObserving();
    };

    protectCounts();

    // Initialize Bootstrap tooltips
    if (typeof bootstrap !== 'undefined') {
        const tooltipTriggerList = document.querySelectorAll('[data-bs-toggle="tooltip"]');
        tooltipTriggerList.forEach(el => new bootstrap.Tooltip(el));
    }

    console.log('ShopHub initialized successfully!');
});

// Export for global access
window.ShopHub = {
    state,
    utils,
    cart,
    wishlist,
    language,
    productsData: window.productsData || [],
    categoriesData: window.categoriesData || []
};
