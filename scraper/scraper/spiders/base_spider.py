from abc import ABC
from time import sleep
from typing import Any
import pika
import pika.adapters.blocking_connection
from scrapy import signals
from typing_extensions import Self
import scrapy
from scrapy.crawler import Crawler

from scraper.spiders.spider_mode import SpiderMode


class BaseSpider(scrapy.Spider, ABC):
    connection: pika.BlockingConnection
    channel: pika.adapters.blocking_connection.BlockingChannel
    exchange_name: str
    queue_name: str
    price_routing_key: str
    product_routing_key: str

    mode: SpiderMode

    def __init__(self, *args: Any, mode: str | None = None, **kwargs: Any) -> None:
        super().__init__(*args, **kwargs)

        self.mode = SpiderMode.parse(mode)
    
    @classmethod
    def from_crawler(cls, crawler: Crawler, *args: Any, **kwargs: Any) -> Self:
        spider = super().from_crawler(crawler, *args, **kwargs)
        
        credentials = pika.PlainCredentials(
            username=spider.settings.get("RABBITMQ_USER"),
            password=spider.settings.get("RABBITMQ_PASS")
        )
        
        params = pika.ConnectionParameters(
            port=spider.settings.get("RABBITMQ_PORT"),
            host=spider.settings.get("RABBITMQ_HOST"),
            credentials=credentials
        )
        
        spider.connection = pika.BlockingConnection(params)
        spider.channel = spider.connection.channel()
        
        spider.exchange_name = spider.settings.get("RABBITMQ_EXCHANGE")
        spider.queue_name = spider.settings.get("RABBITMQ_QUEUE")
        
        spider.price_routing_key = spider.settings.get("ROUTING_KEY_PRICE")
        spider.product_routing_key = spider.settings.get("ROUTING_KEY_PRODUCT")

        spider.channel.exchange_declare(
            exchange=spider.exchange_name,
            exchange_type="topic",
            durable=True
        )

        spider.channel.queue_declare(
            queue=spider.queue_name,
            durable=True
        )
        
        spider.channel.queue_bind(
            exchange=spider.exchange_name,
            queue=spider.queue_name,
            routing_key="#"
        )
        
        crawler.signals.connect(spider.close_connection, signal=signals.spider_closed)

        return spider

    
    def publish_data_to_brocker(self, data: str, key: str) -> None:
        self.channel.basic_publish(
            exchange=self.exchange_name,
            routing_key=f"{self.queue_name}.{self.name}.{key}",
            body=data 
        )
        
    def close_connection(self, spider, reason):
        if hasattr(self, 'connection') and self.connection.is_open:
            self.connection.close()
            self.logger.info("RabbitMQ connection closed.")
    
    def upload_to_r2(self):
        sleep(2)
        self.log("Uploaded object")
        return