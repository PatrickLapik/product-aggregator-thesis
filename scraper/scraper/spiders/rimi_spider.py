from itertools import islice
import json
from typing import Any
from typing_extensions import Self
import scrapy
from scrapy.crawler import Crawler
from scrapy.http import JsonRequest, JsonResponse, Response
from yarl import URL

from scraper.rimi.pages.categories.category_page import RimiCategoryPage
from scraper.rimi.pages.products.product_page import RimiProductPage
from scraper.spiders.base_spider import BaseSpider
from scraper.spiders.spider_mode import SpiderMode
from scraper.rimi.pages.categories.components.proudct_card import (
    RimiCategoryPageProductCardComponent,
)
from scraper.spiders.types.product_price import ProductPrice
from scraper.spiders.types.product_update import ProductUpdate


class RimiSpider(BaseSpider):
    name = "rimi"

    page_size = 80

    base_url: URL

    all_categories_path = "epood/api/v1/content/category-tree"

    @classmethod
    def from_crawler(cls, crawler: Crawler, *args: Any, **kwargs: Any) -> Self:
        spider = super().from_crawler(crawler, *args, **kwargs)

        spider.base_url = URL(spider.settings.get("RIMI_BASE_URL"))

        return spider

    def start_requests(self):
        url = self.base_url / self.all_categories_path

        yield JsonRequest(url=str(url), callback=self.parse_category_response)

    def parse_category_response(self, response: JsonResponse):
        data = response.json()

        for category in data["categories"]:
            # for category in islice(data["categories"], 1):
            category_url = self.base_url / category["url"].lstrip("/")

            yield scrapy.Request(
                url=str(
                    category_url.with_query(pageSize=self.page_size, currentPage=1)
                ),
                callback=self.parse_category_page_response,
                meta={"page": 1, "category_url": category_url},
            )

    def parse_category_page_response(self, response: Response):
        products = RimiCategoryPage(response).product_cards()

        current_page = response.meta["page"]

        if not products:
            self.log(
                f"No product found on page: {current_page}, scraping next category"
            )
            return

        if self.mode == SpiderMode.PRICE_UPDATE:
            self._handle_price_update(products)
        elif self.mode == SpiderMode.PRODUCT_UPDATE:
            yield from self._handle_product_update(products)

        next_page = current_page + 1

        yield scrapy.Request(
            url=str(
                response.meta["category_url"].with_query(
                    pageSize=self.page_size, currentPage=next_page
                )
            ),
            callback=self.parse_category_page_response,
            meta={"page": next_page, "category_url": response.meta["category_url"]},
        )

    def parse_product_details_response(self, response: Response):
        page = RimiProductPage(response)

        main_section = page.product_main()

        product_data: ProductUpdate = {
            "sku": main_section.sku(),
            "url": response.url,
            "title": main_section.title(),
            "image_url": main_section.image_url(),
            "details_html": page.product_details(),
            "price_html": main_section.price_html(),
        }

        self.publish_data_to_brocker(json.dumps(product_data), self.product_routing_key)

    def _handle_price_update(self, products: list[RimiCategoryPageProductCardComponent]) -> None:
        batched_price_data: list[ProductPrice] = []

        for product in products:
            batched_price_data.append(
                {
                    "sku": product.sku(),
                    "price_html": product.price_html() or "No HTML recieved",
                }
            )

        if not batched_price_data:
            return

        self.publish_data_to_brocker(json.dumps(batched_price_data), self.price_routing_key)

    def _handle_product_update(self, products: list[RimiCategoryPageProductCardComponent]):
        for product in products:
            url = product.url(self.base_url)
            if url is None:
                continue

            yield scrapy.Request(url=url, callback=self.parse_product_details_response)
