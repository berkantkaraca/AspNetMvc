namespace MVC_Identity.Models.CartModel
{
    public class Cart
    {
        public Dictionary<int, CartItem> _myCart = new Dictionary<int, CartItem>();

        //Metotlar
        public void AddItem(CartItem cartItem)
        {
            //cartıtem daha önce _myCart içerisine eklenmiş mi?
            if (_myCart.ContainsKey(cartItem.Id))
                _myCart[cartItem.Id].Quantity++; //ürün adedi artırıldı.
            else
                _myCart.Add(cartItem.Id, cartItem); //ürün ekleniyor.
        }
    }
}
