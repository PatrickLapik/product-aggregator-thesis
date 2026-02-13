import ProductCard from '@/components/ProductCard/ProductCard';
import Block from '@/components/ui/Block/Block';
import ItemGrid from '@/components/ui/ItemGrid/ItemGrid';
import Separator from '@/components/ui/Separator/Separator';
import Well from '@/components/ui/Well/Well';
import * as React from 'react';

const Products: React.FunctionComponent = () => {
  const shit = [
    'https://rimibaltic-res.cloudinary.com/image/upload/b_white,c_limit,dpr_1.0,f_auto,q_auto:low,w_350/d_ecommerce:backend-fallback.png/MAT_975422_PCE_EE',
    'https://rimibaltic-res.cloudinary.com/image/upload/b_white,c_limit,dpr_1.0,f_auto,q_auto:low,w_350/d_ecommerce:backend-fallback.png/MAT_200280_PCE_EE'
  ];
  
  const price = [
    [2.49, undefined],
    [1.99, 2.49]
  ]
    

  return (
    <Block>
      <Well>
        <h4>Tooted</h4>
        <Separator />
        <ItemGrid minItemWidth="280px">
          {Array.from({ length: 20 }).map((_, i) => {
            const shittyPrice = price[i % price.length];

            return <ProductCard
              key={i}
              imageUrl={shit[i % shit.length]}
              name="Röst sai seemnetega 200g"
              weight="1.5L"
              price={shittyPrice[0]}
              oldPrice={shittyPrice[1]}
              otherVendorNames={['maxima', 'prisma']}
              unitPrice="€1.59/L"
              label="Soodsaim valik"
              vendorName="rimi"
            />
          })}
        </ItemGrid>
      </Well>
    </Block>
  );
};

export default Products;
