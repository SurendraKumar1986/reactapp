
import { apiRequest } from "../../services/api";

const AUTH_API = "/Auth";

export const authService = {
  loginApi: async (credentials) => {
    const response = await apiRequest(`${AUTH_API}/loginApi`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify(credentials)
    });
    return response;
  }
};
