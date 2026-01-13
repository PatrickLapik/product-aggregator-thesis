from typing import TypedDict

class ProductUpdate(TypedDict):
    sku: str
    title: str
    price_html: str
    image_url: str
    details_html: str