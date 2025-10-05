$(document).ready(function () {
    // Lấy các URL từ data attributes của thẻ nav
    var nav = $('nav.dmx-header-main');
    var searchUrl = nav.data('search-url');
    var detailUrlTemplate = nav.data('detail-url-template');
    var noImageUrl = nav.data('no-image-url');

    // --- Logic Dropdown Menu (Click) ---
    var categoryMenu = $('.category-menu');
    var userProfileMenu = $('.user-profile-menu');

    $(document).on('click', function (event) {
        var target = $(event.target);

        if (target.closest('#categoryMenuButton').length) {
            userProfileMenu.removeClass('open');
            categoryMenu.toggleClass('open');
        } else if (target.closest('#userMenuButton').length) {
            categoryMenu.removeClass('open');
            userProfileMenu.toggleClass('open');
        } else {
            categoryMenu.removeClass('open');
            userProfileMenu.removeClass('open');
        }
    });

    // --- Logic tìm kiếm (AJAX) ---
    var searchInput = $('#searchInput');
    var searchSuggestions = $('#searchSuggestions');

    searchInput.on('input', function () {
        var query = $(this).val().trim();
        if (query.length > 1) {
            $.ajax({
                url: searchUrl,
                type: 'GET',
                data: { q: query },
                success: function (response) {
                    searchSuggestions.empty().removeClass('hidden');
                    if (response && response.length > 0) {
                        response.forEach(function (item) {
                            var detailUrl = detailUrlTemplate.replace('PLACEHOLDER_ID', item._id);
                            var imageUrl = item.image || noImageUrl;
                            var priceText = item.price ? item.price.toLocaleString('vi-VN') + ' ₫' : 'Liên hệ';

                            var suggestionHtml = '<a href="' + detailUrl + '" class="block px-4 py-2 text-gray-800 hover:bg-blue-600 hover:text-white flex items-center">' +
                                '<img src="' + imageUrl + '" alt="' + item.namePro + '" class="w-10 h-10 object-cover mr-3 rounded" onerror="this.onerror=null;this.src=\'' + noImageUrl + '\';">' +
                                '<div>' +
                                '<div class="font-bold">' + item.namePro + '</div>' +
                                '<div class="text-sm text-red-500">' + priceText + '</div>' +
                                '</div></a>';
                            searchSuggestions.append(suggestionHtml);
                        });
                    } else {
                        searchSuggestions.addClass('hidden');
                    }
                },
                error: function () {
                    searchSuggestions.addClass('hidden');
                }
            });
        } else {
            searchSuggestions.empty().addClass('hidden');
        }
    });

    // Đóng gợi ý tìm kiếm khi click ra ngoài
    $(document).on('click', function (e) {
        if (!searchInput.is(e.target) && !searchSuggestions.is(e.target) && searchSuggestions.has(e.target).length === 0) {
            searchSuggestions.addClass('hidden');
        }
    });
});