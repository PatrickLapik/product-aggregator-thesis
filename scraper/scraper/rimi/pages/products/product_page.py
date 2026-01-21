from re import I
import chompjs
from parsel import Selector
from scrapy.http import Response

from scraper.rimi.pages.products.components.main_section import RimiProductPageMainSectionComponent

class RimiProductPage:
    def __init__(self, response: Response):
        self.response = response

    def product_main(self) -> RimiProductPageMainSectionComponent: 
        main = self.response.css('.product__main')[0]
        
        return RimiProductPageMainSectionComponent(main)
    
    def product_details(self):
        details_js_obj = self.response.css(
            'script:contains("Storefront.product_details_page")::text'
        ).get()

        if details_js_obj:
            obj = chompjs.parse_js_object(details_js_obj)
            html = obj['tabs'][0]['html']
        
            selector = Selector(text=html)
            details = selector.css('.product-details').get()
            
            if details:
                return details

        
        return ""
