from itertools import islice
import json
from pathlib import Path
from typing import TypedDict
import scrapy
from scrapy.http import JsonRequest, JsonResponse, Response
from yarl import URL

from scraper.spiders.base_spider import BaseSpider

class RimiSpider(BaseSpider):
    name = "rimi"
    
    page_size = 80
    
    def start_requests(self):
        base_url = self.settings.get("RIMI_BASE_URL")

        url = URL(base_url) / "epood/api/v1/content/category-tree"
        
        yield JsonRequest(url=str(url), callback=self.parse_category_response)

        
    def parse_category_response(self, response: JsonResponse):
        data = response.json()
        
        base_url = self.settings.get("RIMI_BASE_URL")

        for category in data['categories']:
        # for category in islice(data['categories'], 1):
            category_url = URL(base_url) / category['url'].lstrip("/")
            
            yield scrapy.Request(
                url=str(category_url.with_query(
                    pageSize = self.page_size,
                    currentPage = 1
                )),
                callback=self.parse_category_page_response,
                meta={
                    "page": 1,
                    "base_url": category_url
                }
            )

    def parse_category_page_response(self, response: Response):
        products = response.css('.product-grid__item > div')

        current_page = response.meta["page"]
        
        if not products:
            self.log(f"No product found on page: {current_page}, scraping next category")
            return
        
        data = []
        
        for product in products:
            product_data: ProductPriceUpdate = {
                "sku": product.attrib['data-product-code'],
                "priceHtml": product.css('.card__price-wrapper').get('fart')
            }
            
            data.append(product_data)
            
        self.publish_data_to_brocker(json.dumps(data), "price")
        
        next_page = current_page + 1

        yield scrapy.Request(
            url=str(
                response.meta["base_url"].with_query(
                    pageSize=self.page_size,
                    currentPage=next_page
                )
            ),
            callback=self.parse_category_page_response,
            meta={
                "page": next_page,
                "base_url": response.meta["base_url"]
            }
        )
        
        
class ProductPriceUpdate(TypedDict):
    sku: str
    priceHtml: str