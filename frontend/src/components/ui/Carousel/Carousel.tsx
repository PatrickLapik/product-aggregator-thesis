'use client';

import * as React from 'react';
import clsx from 'clsx';
import './styles.css';
import useEmblaCarousel from 'embla-carousel-react';
import { ArrowLeft, ArrowRight } from 'lucide-react';
import Button from '../Button/Button';

interface CarouselProps {
  children: React.ReactNode;
  slideCount?: number;
  className?: string;
}

interface CarouselNavigationButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
  className?: string;
}

type CarouselComponent = React.FC<CarouselProps> & {
  NextButton: React.FC<CarouselNavigationButtonProps>;
  PrevButton: React.FC<CarouselNavigationButtonProps>;
};

const Carousel: CarouselComponent = ({ children, slideCount, className }) => {
  const [emblaRef, emblaApi] = useEmblaCarousel();

  return (
    <div
      className={clsx('carousel__component', className)}
      style={{ '--slides-per-view': slideCount ?? 2 } as React.CSSProperties}
    >
      <div className="carousel__buttons">
        <Carousel.PrevButton
          onClick={() => emblaApi?.scrollPrev()}
          disabled={!emblaApi?.canScrollPrev()}
        />
        <Carousel.NextButton
          onClick={() => emblaApi?.scrollNext()}
          disabled={!emblaApi?.canScrollNext()}
        />
      </div>
      <div className="carousel__viewport" ref={emblaRef}>
        <div className="carousel__container">
          {React.Children.map(children, (child, index) => (
            <div className="carousel__slide" key={index}>
              {child}
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};

const NextButton: React.FC<CarouselNavigationButtonProps> = ({
  className,
  ...rest
}) => {
  return (
    <Button
      theme="icon"
      size="sm"
      aria-label="Next"
      className={clsx('carousel__next-button', className)}
      {...rest}
    >
      <ArrowRight />
    </Button>
  );
};

const PrevButton: React.FC<CarouselNavigationButtonProps> = ({
  className,
  ...rest
}) => {
  return (
    <Button
      theme="icon"
      size="sm"
      aria-label="Previous"
      className={clsx('carousel__prev-button', className)}
      {...rest}
    >
      <ArrowLeft />
    </Button>
  );
};

Carousel.NextButton = NextButton;
Carousel.PrevButton = PrevButton;

export default Carousel;
