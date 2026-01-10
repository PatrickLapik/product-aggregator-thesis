from pathlib import Path

import scrapy
from scrapy.http import Response

class RimiSpider(scrapy.Spider):
    name = "rimi"
    
    async def start(self):
        urls = [
            "https://www.rimi.ee/epood/ee/tooted/talu-toidab/talu-toidab-maiustused-snakid/talu-toidab-maiustused/mahe-kakaokupsis-takumetsa-125g/p/1020508",
            "https://www.rimi.ee/epood/ee/tooted/talu-toidab/talu-toidab-piimatooted-munad/mahemuna-m-kikerikii/p/284397"   
        ];
        
        for url in urls:
            yield scrapy.Request(url=url, callback=self.parse)
    
    def parse(self, response: Response):
        filename = f"{response.url.split('/')[-1]}.html"
        Path(filename).write_bytes(response.body)
        self.log(f"Saved file {filename}")