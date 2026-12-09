import pytest
from selenium import webdriver

@pytest.fixture
def navegador():
    driver = webdriver.Chrome()
    driver.maximize_window()
    driver.get("http://localhost:5106")

    yield driver

    driver.quit()