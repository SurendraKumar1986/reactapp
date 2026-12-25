
import { apiRequest } from "../../services/api";

const PRODUCT_API = "/Product";

export const productService = {
  getAllProducts: async () => {
    const response = await apiRequest(`${PRODUCT_API}/GetAllProducts`);
    return response.results || [];
  },
};
