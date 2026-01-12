from abc import ABC
import json
from time import sleep
from typing import Any
import pika
from scrapy import settings, signals
from typing_extensions import Self
import scrapy
from scrapy.crawler import Crawler


class BaseSpider(scrapy.Spider, ABC):
    @classmethod
    def from_crawler(cls, crawler: Crawler, *args: Any, **kwargs: Any) -> Self:
        spider = super().from_crawler(crawler, *args, **kwargs)
        
        crawler.signals.connect(spider.close_connection, signal=signals.spider_closed)

        return spider
    
    def __init__(self, name: str | None = None, **kwargs: Any):
        super().__init__(name, **kwargs)
        
        params = pika.ConnectionParameters(
            host=self.settings.get("RABBITMQ_HOST"),
            port=self.settings.get("RABBITMQ_PORT")
        )
        
        self.connection = pika.BlockingConnection(params)
        self.channel = self.connection.channel()
        
        self.exchange_name = self.settings.get("RABBITMQ_EXCHANGE")
        
        self.channel.exchange_declare(
            exchange=self.exchange_name,
            exchange_type='topic',
            durable=True
        )

    
    def push_data(self, dict: dict) -> None:
        self.channel.basic_publish(
            exchange=self.exchange_name,
            routing_key=f"{self.name}.data",
            body=json.dumps(dict) 
        )
        
    def close_connection(self, spider, reason):
        if hasattr(self, 'connection') and self.connection.is_open:
            self.connection.close()
            self.logger.info("RabbitMQ connection closed.")
    
    def upload_to_r2(self):
        sleep(2)
        self.log("Uploaded object")
        return