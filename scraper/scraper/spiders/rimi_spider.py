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
        products = response.css('.card__details').getall()

        current_page = response.meta["page"]
        
        if not products:
            self.log(f"No product found on page: {current_page}, scraping next category")
            return
        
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