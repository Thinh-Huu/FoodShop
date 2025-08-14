$(document).ready(function () {
    let currentPage = 1;
    let currentCategory = 'All';
    let currentSearchTerm = '';
    let currentSortOrder = 'newest';
    let minPrice = '';
    let maxPrice = '';
    let debounceTimer;

    // Load categories for slider
    function loadCategories() {
        $.ajax({
            url: '/Home/GetCategories',
            type: 'GET',
            success: function (categories) {
                let sliderHtml = '<div class="category-item active" data-category="All">' +
                    '<i class="bi bi-grid-3x3-gap"></i>' +
                    '<span>Tất cả</span>' +
                    '</div>';
                
                categories.forEach(function(category) {
                    sliderHtml += '<div class="category-item" data-category="' + category.name + '">' +
                        '<i class="bi bi-tag"></i>' +
                        '<span>' + category.name + '</span>' +
                        '</div>';
                });
                
                $('#category-slider').html(sliderHtml);
                
                // Add click event handlers for category items
                $('#category-slider .category-item').on('click', function (e) {
                    e.preventDefault();
                    
                    // Remove active class from both sidebar and slider
                    $('#category-filter .list-group-item, #category-slider .category-item').removeClass('active');
                    
                    // Add active class to clicked item
                    $(this).addClass('active');
                    
                    currentCategory = $(this).data('category');
                    currentPage = 1; // Reset to first page
                    fetchProducts();
                });
            },
            error: function (err) {
                console.error("Failed to load categories: ", err);
            }
        });
    }

    function fetchProducts() {
        // Show a loading indicator (optional)
        $('#product-list-container').html('<div class="text-center"><div class="spinner-border" role="status"><span class="visually-hidden">Loading...</span></div></div>');

        $.ajax({
            url: '/Product/FilterAjax',
            type: 'GET',
            data: {
                page: currentPage,
                category: currentCategory,
                searchTerm: currentSearchTerm,
                sortOrder: currentSortOrder,
                minPrice: minPrice,
                maxPrice: maxPrice
            },
            success: function (result) {
                $('#product-list-container').html(result);
                // The pagination data should be ideally passed in headers or a JSON object
                // For now, we assume the partial view might contain it or we manage it client-side
                // Let's update pagination based on whether the returned page is empty or not.
                // A more robust solution would be to return total page count from the server.
            },
            error: function (err) {
                console.error("An error occurred: ", err);
                $('#product-list-container').html('<p class="text-danger">Đã xảy ra lỗi khi tải sản phẩm.</p>');
            }
        });
    }

    // --- Event Handlers ---

    // Category filter - both sidebar and slider
    $('#category-filter .list-group-item, #category-slider .category-item').on('click', function (e) {
        e.preventDefault();
        
        // Remove active class from both sidebar and slider
        $('#category-filter .list-group-item, #category-slider .category-item').removeClass('active');
        
        // Add active class to clicked item
        $(this).addClass('active');
        
        currentCategory = $(this).data('category');
        currentPage = 1; // Reset to first page
        fetchProducts();
    });

    // Sort order
    $('#sort-order').on('change', function () {
        currentSortOrder = $(this).val();
        currentPage = 1; // Reset to first page
        fetchProducts();
    });

    // Search
    function triggerSearch() {
        currentSearchTerm = $('#search-term').val();
        currentPage = 1; // Reset to first page
        fetchProducts();
    }

    $('#search-button').on('click', triggerSearch);
    $('#search-term').on('keyup', function(e) {
        if (e.key === 'Enter') {
            triggerSearch();
        }
    });

    // Load categories when page is ready
    loadCategories();

    // Price filter with debounce
    $('#minPrice, #maxPrice').on('keyup', function () {
        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(function () {
            minPrice = $('#minPrice').val();
            maxPrice = $('#maxPrice').val();
            currentPage = 1; // Reset to first page
            fetchProducts();
        }, 500); // 500ms delay
    });

    // Pagination (delegated event handler)
    $(document).on('click', '.pagination a', function (e) {
        e.preventDefault();
        currentPage = $(this).data('page');
        fetchProducts();
    });

    // Initial load is handled by the server-side render
});
