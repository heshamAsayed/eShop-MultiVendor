///* ============================================
//   ShopHub - Data Store
//   ============================================ */

//// Sample Products Data
//const productsData = [
//    {
//        id: 1,
//        name: "Apple iPhone 15 Pro Max 256GB",
//        nameAr: "آيفون 15 برو ماكس 256 جيجابايت",
//        slug: "iphone-15-pro-max",
//        description: "The most powerful iPhone ever with A17 Pro chip, titanium design, and advanced camera system.",
//        price: 1199,
//        salePrice: 1099,
//        image: "https://images.unsplash.com/photo-1695048133142-1a20484d2569?w=400",
//        images: [
//            "https://images.unsplash.com/photo-1695048133142-1a20484d2569?w=600",
//            "https://images.unsplash.com/photo-1592750475338-74b7b21085ab?w=600"
//        ],
//        category: "electronics",
//        categoryAr: "إلكترونيات",
//        brand: "Apple",
//        rating: 4.8,
//        reviewCount: 245,
//        stock: 50,
//        sold: 1250,
//        featured: true,
//        isNew: true,
//        colors: ["#000000", "#F5F5DC", "#1a1a2e", "#E8E8E8"],
//        variants: ["128GB", "256GB", "512GB", "1TB"]
//    },
//    {
//        id: 2,
//        name: "Samsung Galaxy S24 Ultra 512GB",
//        nameAr: "سامسونج جالكسي S24 ألترا 512 جيجابايت",
//        description: "The ultimate Galaxy experience with AI features, S Pen, and 200MP camera.",
//        price: 1299,
//        salePrice: null,
//        image: "https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?w=400",
//        images: [],
//        category: "electronics",
//        categoryAr: "إلكترونيات",
//        brand: "Samsung",
//        rating: 4.7,
//        reviewCount: 189,
//        stock: 35,
//        sold: 890,
//        featured: true,
//        isNew: true,
//        colors: ["#000000", "#E8E8E8", "#FFD700"],
//        variants: ["256GB", "512GB", "1TB"]
//    },
//    {
//        id: 3,
//        name: "Sony WH-1000XM5 Wireless Headphones",
//        nameAr: "سوني WH-1000XM5 سماعات لاسلكية",
//        description: "Industry-leading noise cancellation with exceptional sound quality.",
//        price: 399,
//        salePrice: 349,
//        image: "https://images.unsplash.com/photo-1618366712010-f4ae9c647dcb?w=400",
//        images: [],
//        category: "electronics",
//        categoryAr: "إلكترونيات",
//        brand: "Sony",
//        rating: 4.9,
//        reviewCount: 567,
//        stock: 100,
//        sold: 2100,
//        featured: true,
//        isNew: false,
//        colors: ["#000000", "#F5F5DC"],
//        variants: []
//    },
//    {
//        id: 4,
//        name: "MacBook Pro 16\" M3 Pro",
//        nameAr: "ماك بوك برو 16 بوصة M3 Pro",
//        description: "Supercharged by M3 Pro chip. Unprecedented power for demanding workflows.",
//        price: 2499,
//        salePrice: 2299,
//        image: "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=400",
//        images: [],
//        category: "electronics",
//        categoryAr: "إلكترونيات",
//        brand: "Apple",
//        rating: 4.9,
//        reviewCount: 312,
//        stock: 25,
//        sold: 456,
//        featured: true,
//        isNew: true,
//        colors: ["#C0C0C0", "#1a1a2e"],
//        variants: ["18GB RAM", "36GB RAM", "48GB RAM"]
//    },
//    {
//        id: 5,
//        name: "Nike Air Jordan 1 Retro High",
//        nameAr: "نايكي إير جوردان 1 ريترو",
//        description: "The iconic silhouette that started it all. Premium leather and classic design.",
//        price: 180,
//        salePrice: 150,
//        image: "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400",
//        images: [],
//        category: "fashion",
//        categoryAr: "أزياء",
//        brand: "Nike",
//        rating: 4.7,
//        reviewCount: 892,
//        stock: 200,
//        sold: 3500,
//        featured: true,
//        isNew: false,
//        colors: ["#FF0000", "#000000", "#FFFFFF"],
//        variants: ["US 7", "US 8", "US 9", "US 10", "US 11", "US 12"]
//    },
//    {
//        id: 6,
//        name: "Dyson V15 Detect Vacuum",
//        nameAr: "دايسون V15 مكنسة كهربائية",
//        description: "Powerful cordless vacuum with laser dust detection technology.",
//        price: 749,
//        salePrice: null,
//        image: "https://images.unsplash.com/photo-1558317374-067fb5f30001?w=400",
//        images: [],
//        category: "home",
//        categoryAr: "منزل وحديقة",
//        brand: "Dyson",
//        rating: 4.8,
//        reviewCount: 234,
//        stock: 45,
//        sold: 678,
//        featured: false,
//        isNew: true,
//        colors: ["#4169E1", "#FFD700"],
//        variants: []
//    },
//    {
//        id: 7,
//        name: "LEGO Star Wars Millennium Falcon",
//        nameAr: "ليغو حرب النجوم ميلينيوم فالكون",
//        description: "Ultimate collector series with 7541 pieces. A must-have for Star Wars fans.",
//        price: 849,
//        salePrice: 799,
//        image: "https://images.unsplash.com/photo-1585366119957-e9730b6d0f60?w=400",
//        images: [],
//        category: "toys",
//        categoryAr: "ألعاب",
//        brand: "LEGO",
//        rating: 5.0,
//        reviewCount: 156,
//        stock: 20,
//        sold: 340,
//        featured: true,
//        isNew: false,
//        colors: [],
//        variants: []
//    },
//    {
//        id: 8,
//        name: "Dior Sauvage Eau de Toilette 100ml",
//        nameAr: "ديور سوفاج عطر 100 مل",
//        description: "Raw and noble fragrance. Fresh and powerful composition.",
//        price: 140,
//        salePrice: null,
//        image: "https://images.unsplash.com/photo-1541643600914-78b084683601?w=400",
//        images: [],
//        category: "beauty",
//        categoryAr: "جمال وعناية",
//        brand: "Dior",
//        rating: 4.8,
//        reviewCount: 1245,
//        stock: 150,
//        sold: 5600,
//        featured: true,
//        isNew: false,
//        colors: [],
//        variants: ["60ml", "100ml", "200ml"]
//    },
//    {
//        id: 9,
//        name: "Samsung 65\" Neo QLED 8K Smart TV",
//        nameAr: "سامسونج 65 بوصة نيو كيو إل إد 8K",
//        description: "Stunning 8K resolution with Neural Quantum Processor.",
//        price: 3499,
//        salePrice: 2999,
//        image: "https://images.unsplash.com/photo-1593359677879-a4bb92f829d1?w=400",
//        images: [],
//        category: "electronics",
//        categoryAr: "إلكترونيات",
//        brand: "Samsung",
//        rating: 4.6,
//        reviewCount: 89,
//        stock: 15,
//        sold: 234,
//        featured: false,
//        isNew: true,
//        colors: [],
//        variants: ["55\"", "65\"", "75\"", "85\""]
//    },
//    {
//        id: 10,
//        name: "Adidas Ultraboost 23 Running Shoes",
//        nameAr: "أديداس ألترا بوست 23 حذاء رياضي",
//        description: "Premium comfort and energy return for the ultimate running experience.",
//        price: 190,
//        salePrice: 160,
//        image: "https://images.unsplash.com/photo-1491553895911-0055uj1d?w=400",
//        images: [],
//        category: "fashion",
//        categoryAr: "أزياء",
//        brand: "Adidas",
//        rating: 4.7,
//        reviewCount: 456,
//        stock: 180,
//        sold: 1890,
//        featured: false,
//        isNew: true,
//        colors: ["#000000", "#FFFFFF", "#0000FF"],
//        variants: ["US 7", "US 8", "US 9", "US 10", "US 11"]
//    },
//    {
//        id: 11,
//        name: "PlayStation 5 Console",
//        nameAr: "بلايستيشن 5",
//        description: "Next-gen gaming console with ultra-high speed SSD and stunning graphics.",
//        price: 499,
//        salePrice: null,
//        image: "https://images.unsplash.com/photo-1606813907291-d86efa9b94db?w=400",
//        images: [],
//        category: "electronics",
//        categoryAr: "إلكترونيات",
//        brand: "Sony",
//        rating: 4.9,
//        reviewCount: 2345,
//        stock: 30,
//        sold: 8900,
//        featured: true,
//        isNew: false,
//        colors: ["#FFFFFF", "#000000"],
//        variants: ["Digital Edition", "Disc Edition"]
//    },
//    {
//        id: 12,
//        name: "Ray-Ban Aviator Classic Sunglasses",
//        nameAr: "ري بان أفياتور كلاسيك نظارة شمسية",
//        description: "Timeless design with iconic pilot shape. Crystal clear lenses.",
//        price: 161,
//        salePrice: 140,
//        image: "https://images.unsplash.com/photo-1572635196237-14b3f281503f?w=400",
//        images: [],
//        category: "fashion",
//        categoryAr: "أزياء",
//        brand: "Ray-Ban",
//        rating: 4.6,
//        reviewCount: 678,
//        stock: 90,
//        sold: 2340,
//        featured: false,
//        isNew: false,
//        colors: ["#FFD700", "#C0C0C0", "#000000"],
//        variants: ["Small", "Medium", "Large"]
//    }
//];

//// Categories Data
//const categoriesData = [
//    { id: 1, name: "Electronics", nameAr: "إلكترونيات", slug: "electronics", icon: "fas fa-laptop", count: 1250 },
//    { id: 2, name: "Fashion", nameAr: "أزياء", slug: "fashion", icon: "fas fa-tshirt", count: 3450 },
//    { id: 3, name: "Home & Garden", nameAr: "منزل وحديقة", slug: "home", icon: "fas fa-home", count: 890 },
//    { id: 4, name: "Beauty", nameAr: "جمال وعناية", slug: "beauty", icon: "fas fa-spa", count: 1230 },
//    { id: 5, name: "Toys", nameAr: "ألعاب", slug: "toys", icon: "fas fa-gamepad", count: 567 },
//    { id: 6, name: "Sports", nameAr: "رياضة", slug: "sports", icon: "fas fa-futbol", count: 789 },
//    { id: 7, name: "Books", nameAr: "كتب", slug: "books", icon: "fas fa-book", count: 2100 }
//];

//// Brands Data
//const brandsData = [
//    { id: 1, name: "Apple", slug: "apple", count: 156 },
//    { id: 2, name: "Samsung", slug: "samsung", count: 234 },
//    { id: 3, name: "Sony", slug: "sony", count: 89 },
//    { id: 4, name: "Nike", slug: "nike", count: 345 },
//    { id: 5, name: "Adidas", slug: "adidas", count: 267 },
//    { id: 6, name: "Dyson", slug: "dyson", count: 45 },
//    { id: 7, name: "LEGO", slug: "lego", count: 78 },
//    { id: 8, name: "Dior", slug: "dior", count: 123 }
//];

//// Countries Data
//const countriesData = [
//    { code: "SA", name: "Saudi Arabia", nameAr: "السعودية", currency: "SAR", flag: "🇸🇦" },
//    { code: "AE", name: "UAE", nameAr: "الإمارات", currency: "AED", flag: "🇦🇪" },
//    { code: "EG", name: "Egypt", nameAr: "مصر", currency: "EGP", flag: "🇪🇬" },
//    { code: "KW", name: "Kuwait", nameAr: "الكويت", currency: "KWD", flag: "🇰🇼" },
//    { code: "QA", name: "Qatar", nameAr: "قطر", currency: "QAR", flag: "🇶🇦" },
//    { code: "BH", name: "Bahrain", nameAr: "البحرين", currency: "BHD", flag: "🇧🇭" },
//    { code: "OM", name: "Oman", nameAr: "عمان", currency: "OMR", flag: "🇴🇲" },
//    { code: "JO", name: "Jordan", nameAr: "الأردن", currency: "JOD", flag: "🇯🇴" },
//    { code: "LB", name: "Lebanon", nameAr: "لبنان", currency: "LBP", flag: "🇱🇧" },
//    { code: "MA", name: "Morocco", nameAr: "المغرب", currency: "MAD", flag: "🇲🇦" },
//    { code: "US", name: "United States", nameAr: "أمريكا", currency: "USD", flag: "🇺🇸" },
//    { code: "GB", name: "United Kingdom", nameAr: "بريطانيا", currency: "GBP", flag: "🇬🇧" }
//];

//// Sample Reviews Data
//const reviewsData = [
//    {
//        id: 1,
//        productId: 1,
//        userId: 1,
//        userName: "Ahmed Mohamed",
//        userAvatar: "https://i.pravatar.cc/100?img=1",
//        rating: 5,
//        title: "Excellent phone!",
//        comment: "This is the best iPhone I've ever owned. The camera quality is amazing and the battery life is incredible.",
//        date: "2024-01-15",
//        helpful: 24
//    },
//    {
//        id: 2,
//        productId: 1,
//        userId: 2,
//        userName: "Sara Ali",
//        userAvatar: "https://i.pravatar.cc/100?img=5",
//        rating: 4,
//        title: "Great but expensive",
//        comment: "The phone is great but the price is a bit high. Overall, very satisfied with the purchase.",
//        date: "2024-01-10",
//        helpful: 12
//    },
//    {
//        id: 3,
//        productId: 1,
//        userId: 3,
//        userName: "Mohammed Hassan",
//        userAvatar: "https://i.pravatar.cc/100?img=3",
//        rating: 5,
//        title: "Perfect for photography",
//        comment: "As a photographer, I'm very impressed with the camera capabilities. The 5x zoom is amazing!",
//        date: "2024-01-05",
//        helpful: 8
//    }
//];

//// Sample Orders Data
//const ordersData = [
//    {
//        id: "ORD-2024-001",
//        date: "2024-01-15",
//        status: "delivered",
//        items: [
//            { name: "Apple iPhone 15 Pro Max", quantity: 1, price: 1099, image: "https://images.unsplash.com/photo-1695048133142-1a20484d2569?w=100" }
//        ],
//        subtotal: 1099,
//        shipping: 0,
//        total: 1099
//    },
//    {
//        id: "ORD-2024-002",
//        date: "2024-01-20",
//        status: "shipped",
//        items: [
//            { name: "Sony WH-1000XM5", quantity: 1, price: 349, image: "https://images.unsplash.com/photo-1618366712010-f4ae9c647dcb?w=100" },
//            { name: "Nike Air Jordan 1", quantity: 1, price: 150, image: "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=100" }
//        ],
//        subtotal: 499,
//        shipping: 15,
//        total: 514
//    },
//    {
//        id: "ORD-2024-003",
//        date: "2024-01-25",
//        status: "processing",
//        items: [
//            { name: "PlayStation 5 Console", quantity: 1, price: 499, image: "https://images.unsplash.com/photo-1606813907291-d86efa9b94db?w=100" }
//        ],
//        subtotal: 499,
//        shipping: 0,
//        total: 499
//    }
//];

//// Export for use in other files
//if (typeof module !== 'undefined' && module.exports) {
//    module.exports = {
//        productsData,
//        categoriesData,
//        brandsData,
//        countriesData,
//        reviewsData,
//        ordersData
//    };
//}
