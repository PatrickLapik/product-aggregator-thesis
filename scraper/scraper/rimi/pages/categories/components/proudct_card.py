from parsel import Selector
from yarl import URL

class RimiCategoryPageProductCardComponent:
    def __init__(self, selector: Selector):
        self.selector = selector

    def sku(self):
        return self.selector.attrib['data-product-code'] or ""

    def price_html(self):
        return self.selector.css('.card__price-wrapper').get('No HTML recieved')
        
    def url(self, base_url : URL):
        href = self.selector.css('.card__url::attr(href)').get('')

        url = base_url / href.lstrip("/")

        return str(url)
