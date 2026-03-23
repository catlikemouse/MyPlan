#!/bin/bash

# MyPlan API 测试脚本

API_URL="http://localhost:5247"

echo "========================================="
echo "MyPlan API 测试"
echo "========================================="
echo ""

# 1. 健康检查
echo "1. 健康检查..."
curl -s $API_URL/ | jq -r '.'
echo -e "\n"

# 2. 获取所有计划
echo "2. 获取所有计划..."
curl -s $API_URL/api/plans | jq '.'
echo -e "\n"

# 3. 创建新计划
echo "3. 创建新计划..."
NEW_PLAN=$(curl -s -X POST $API_URL/api/plans \
  -H "Content-Type: application/json" \
  -d '{"title":"测试计划","content":"这是一个测试计划","createdAt":"'$(date -u +"%Y-%m-%dT%H:%M:%S.000Z")'"}')
echo $NEW_PLAN | jq '.'
PLAN_ID=$(echo $NEW_PLAN | jq -r '.id')
echo "创建的计划 ID: $PLAN_ID"
echo -e "\n"

# 4. 获取单个计划
echo "4. 获取计划 ID: $PLAN_ID..."
curl -s $API_URL/api/plans/$PLAN_ID | jq '.'
echo -e "\n"

# 5. 更新计划
echo "5. 更新计划 ID: $PLAN_ID..."
curl -s -X PUT $API_URL/api/plans/$PLAN_ID \
  -H "Content-Type: application/json" \
  -d '{"title":"更新的计划","content":"这是更新后的内容","createdAt":"'$(date -u +"%Y-%m-%dT%H:%M:%S.000Z")'"}' | jq '.'
echo -e "\n"

# 6. 切换完成状态
echo "6. 切换计划完成状态..."
curl -s -X PUT $API_URL/api/plans/$PLAN_ID/toggle | jq '.'
echo -e "\n"

# 7. 再次切换完成状态
echo "7. 再次切换计划完成状态..."
curl -s -X PUT $API_URL/api/plans/$PLAN_ID/toggle | jq '.'
echo -e "\n"

# 8. 删除计划
echo "8. 删除计划 ID: $PLAN_ID..."
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" -X DELETE $API_URL/api/plans/$PLAN_ID)
echo "HTTP 状态码: $HTTP_CODE"
if [ "$HTTP_CODE" = "204" ]; then
    echo "✓ 删除成功"
else
    echo "✗ 删除失败"
fi
echo -e "\n"

# 9. 验证删除
echo "9. 验证计划已删除..."
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" $API_URL/api/plans/$PLAN_ID)
echo "HTTP 状态码: $HTTP_CODE"
if [ "$HTTP_CODE" = "404" ]; then
    echo "✓ 计划已成功删除"
else
    echo "✗ 计划仍然存在"
fi
echo -e "\n"

echo "========================================="
echo "测试完成！"
echo "========================================="
