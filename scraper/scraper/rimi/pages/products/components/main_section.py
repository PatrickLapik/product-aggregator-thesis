from parsel import Selector


class RimiProductPageMainSectionComponent:
    def __init__(self, selector: Selector):
        self.selector = selector
    
    def image_url(self):
        url = self.selector.css('img').attrib['src']
        
        return url or ""
    
    def title(self):
        title = self.selector.css('h1::text').get()
        
        return title or ""
    
    def price_html(self):
        html = self.selector.css('.price-wrapper').get()
        
        return html or ""
    
    def sku(self):
        sku = self.selector.attrib['data-product-code']
        
        return sku or ""