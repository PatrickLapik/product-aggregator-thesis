import chompjs
from scrapy.http import Response

from scraper.rimi.pages.products.components.main_section import RimiProductPageMainSectionComponent

class RimiProductPage:
    def __init__(self, response: Response):
        self.response = response

    def product_main(self) -> RimiProductPageMainSectionComponent: 
        main = self.response.css('.product__main')[0]
        
        return RimiProductPageMainSectionComponent(main)
    
    def product_details(self):
        details = self.response.css(
            'script:contains("Storefront.product_details_page")::text'
        ).get()

        if details:
            obj = chompjs.parse_js_object(details)
            return obj['tabs'][0]['html'] 
        
        return ""
