from scrapy.http import Response

from scraper.rimi.pages.categories.components.proudct_card import RimiCategoryPageProductCardComponent

class RimiCategoryPage:
    def __init__(self, response: Response):
        self.response = response

    def product_cards(self) -> list[RimiCategoryPageProductCardComponent]: 
        return [RimiCategoryPageProductCardComponent(card) for card in self.response.css('.product-grid__item > div')]
        
